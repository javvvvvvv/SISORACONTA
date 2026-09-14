# Especificación: Motor CFDI 4.0, Contabilizador Dinámico y Auditoría Fiscal en C#

## 1. Servicio de Deserialización de CFDI 4.0 con LINQ to XML

```csharp
namespace SistemaContable.Infrastructure.Services;

using System.Xml.Linq;

public record CfdiMetadatos(
    string Uuid,
    string RfcEmisor,
    string NombreEmisor,
    string RfcReceptor,
    string NombreReceptor,
    string MetodoPago, // PUE o PPD
    string FormaPago, // 01, 02, 03, 04, etc.
    decimal Subtotal,
    decimal Total,
    decimal IvaTrasladado,
    decimal RetencionIsr,
    decimal RetencionIva,
    string TipoDeComprobante, // I (Ingreso), E (Egreso), P (Pago), N (Nómina)
    List<CfdiDocumentoRelacionado> DocumentosRelacionados
);

public record CfdiDocumentoRelacionado(
    string IdDocumento, // UUID de la factura relacionada
    decimal ImportePagado,
    decimal ImporteSaldoInsoluto,
    decimal IvaTrasladadoBase,
    decimal IvaTrasladadoImporte
);

public class SatCfdiParserService
{
    private static readonly XNamespace Cfdi40 = "http://www.sat.gob.mx/cfd/4";
    private static readonly XNamespace Tfd = "http://www.sat.gob.mx/TimbreFiscalDigital";
    private static readonly XNamespace Pago20 = "http://www.sat.gob.mx/Pagos20";

    public CfdiMetadatos ParsearXml(Stream xmlStream)
    {
        var doc = XDocument.Load(xmlStream);
        var root = doc.Root ?? throw new InvalidOperationException("Estructura XML vacía o inválida.");

        var timbre = doc.Descendants(Tfd + "TimbreFiscalDigital").FirstOrDefault();
        var uuid = timbre?.Attribute("UUID")?.Value
            ?? throw new InvalidOperationException("El comprobante XML carece del nodo TimbreFiscalDigital (UUID).");

        var emisor = root.Element(Cfdi40 + "Emisor");
        var receptor = root.Element(Cfdi40 + "Receptor");

        var doctosRelacionados = new List<CfdiDocumentoRelacionado>();
        foreach (var docto in doc.Descendants(Pago20 + "DoctoRelacionado"))
        {
            var impPagado = decimal.Parse(docto.Attribute("ImpPagado")?.Value ?? "0");
            var impSaldoInsoluto = decimal.Parse(docto.Attribute("ImpSaldoInsoluto")?.Value ?? "0");

            // Extraer desglose de IVA del pago si existe en nodo TrasladosDR
            var trasladoDr = docto.Descendants(Pago20 + "TrasladoDR")
                .FirstOrDefault(t => t.Attribute("ImpuestoDR")?.Value == "002");
            var ivaBase = decimal.Parse(trasladoDr?.Attribute("BaseDR")?.Value ?? "0");
            var ivaImporte = decimal.Parse(trasladoDr?.Attribute("ImporteDR")?.Value ?? "0");

            doctosRelacionados.Add(new CfdiDocumentoRelacionado(
                IdDocumento: docto.Attribute("IdDocumento")?.Value ?? string.Empty,
                ImportePagado: impPagado,
                ImporteSaldoInsoluto: impSaldoInsoluto,
                IvaTrasladadoBase: ivaBase,
                IvaTrasladadoImporte: ivaImporte
            ));
        }

        return new CfdiMetadatos(
            Uuid: uuid.ToUpperInvariant(),
            RfcEmisor: emisor?.Attribute("Rfc")?.Value ?? string.Empty,
            NombreEmisor: emisor?.Attribute("Nombre")?.Value ?? string.Empty,
            RfcReceptor: receptor?.Attribute("Rfc")?.Value ?? string.Empty,
            NombreReceptor: receptor?.Attribute("Nombre")?.Value ?? string.Empty,
            MetodoPago: root.Attribute("MetodoPago")?.Value ?? string.Empty,
            FormaPago: root.Attribute("FormaPago")?.Value ?? string.Empty,
            Subtotal: decimal.Parse(root.Attribute("SubTotal")?.Value ?? "0"),
            Total: decimal.Parse(root.Attribute("Total")?.Value ?? "0"),
            IvaTrasladado: ExtraerImpuesto(doc, "002", esRetencion: false),
            RetencionIsr: ExtraerImpuesto(doc, "001", esRetencion: true),
            RetencionIva: ExtraerImpuesto(doc, "002", esRetencion: true),
            TipoDeComprobante: root.Attribute("TipoDeComprobante")?.Value ?? "I",
            DocumentosRelacionados: doctosRelacionados
        );
    }

    private decimal ExtraerImpuesto(XDocument doc, string claveImpuesto, bool esRetencion)
    {
        var nombreNodo = esRetencion ? "Retencion" : "Traslado";
        var atributoImpuesto = esRetencion ? "Impuesto" : "Impuesto";

        var nodos = doc.Descendants(Cfdi40 + nombreNodo)
            .Where(n => n.Attribute(atributoImpuesto)?.Value == claveImpuesto);

        return nodos.Sum(n => decimal.Parse(n.Attribute("Importe")?.Value ?? "0"));
    }
}
```

## 2. Contabilizador Dinámico de Pólizas a Partir de Eventos Fiscales

```csharp
namespace SistemaContable.Application.Services;

using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;
using SistemaContable.Infrastructure.Services;

public class ContabilizadorDinamicoService
{
    // Cuentas de control SAT estándar (configurables en base de datos)
    private static readonly Guid CuentaIvaPendienteAcreditar = Guid.Parse("11800000-0000-0000-0000-000000000001");
    private static readonly Guid CuentaIvaAcreditablePagado = Guid.Parse("11900000-0000-0000-0000-000000000001");
    private static readonly Guid CuentaIvaNoCobrado = Guid.Parse("20800000-0000-0000-0000-000000000001");
    private static readonly Guid CuentaIvaTrasladadoCobrado = Guid.Parse("20900000-0000-0000-0000-000000000001");

    public Poliza GenerarProvisionCompraPpd(
        CfdiMetadatos cfdi,
        Guid cuentaGastoId,
        Guid cuentaProveedorId,
        int siguienteFolio)
    {
        var poliza = new Poliza
        {
            EntidadRfc = cfdi.RfcReceptor,
            Ejercicio = DateTime.UtcNow.Year,
            Periodo = DateTime.UtcNow.Month,
            Tipo = TipoPoliza.Diario,
            Folio = siguienteFolio,
            Fecha = DateOnly.FromDateTime(DateTime.UtcNow),
            Concepto = $"Provisión Compra/Gasto Fac: {cfdi.Uuid[..8]} - {cfdi.NombreEmisor}"
        };

        int partida = 1;

        // 1. Cargo a Gastos / Inventarios
        poliza.Detalles.Add(new PolizaDetalle
        {
            NumeroPartida = partida++,
            CuentaId = cuentaGastoId,
            ConceptoPartida = $"Gasto devengado UUID {cfdi.Uuid[..8]}",
            Debe = cfdi.Subtotal,
            Haber = 0m,
            UuidCfdi = Guid.Parse(cfdi.Uuid)
        });

        // 2. Cargo a IVA Pendiente de Acreditar (flujo de efectivo diferido)
        if (cfdi.IvaTrasladado > 0m)
        {
            poliza.Detalles.Add(new PolizaDetalle
            {
                NumeroPartida = partida++,
                CuentaId = CuentaIvaPendienteAcreditar,
                ConceptoPartida = "IVA trasladado pendiente de pago",
                Debe = cfdi.IvaTrasladado,
                Haber = 0m,
                UuidCfdi = Guid.Parse(cfdi.Uuid)
            });
        }

        // 3. Abono a Proveedores (Total)
        poliza.Detalles.Add(new PolizaDetalle
        {
            NumeroPartida = partida++,
            CuentaId = cuentaProveedorId,
            ConceptoPartida = $"Pasivo Proveedor {cfdi.RfcEmisor}",
            Debe = 0m,
            Haber = cfdi.Total,
            UuidCfdi = Guid.Parse(cfdi.Uuid)
        });

        poliza.ValidarPartidaDoble();
        return poliza;
    }

    public Poliza GenerarTraspasoIvaPorComplementoPago(
        CfdiMetadatos cfdiRep,
        Guid cuentaProveedorId,
        Guid cuentaBancoId,
        int siguienteFolio)
    {
        var poliza = new Poliza
        {
            EntidadRfc = cfdiRep.RfcReceptor,
            Ejercicio = DateTime.UtcNow.Year,
            Periodo = DateTime.UtcNow.Month,
            Tipo = TipoPoliza.Egresos,
            Folio = siguienteFolio,
            Fecha = DateOnly.FromDateTime(DateTime.UtcNow),
            Concepto = $"Pago a Proveedor y Traspaso IVA REP: {cfdiRep.Uuid[..8]}"
        };

        int partida = 1;
        decimal totalLiquidado = 0m;
        decimal totalIvaEfectivo = 0m;

        foreach (var docto in cfdiRep.DocumentosRelacionados)
        {
            totalLiquidado += docto.ImportePagado;
            totalIvaEfectivo += docto.IvaTrasladadoImporte;
        }

        // 1. Cargo a Proveedor (cancelando pasivo)
        poliza.Detalles.Add(new PolizaDetalle
        {
            NumeroPartida = partida++,
            CuentaId = cuentaProveedorId,
            ConceptoPartida = $"Liquidación factura proveedor REP {cfdiRep.Uuid[..8]}",
            Debe = totalLiquidado,
            Haber = 0m,
            UuidCfdi = Guid.Parse(cfdiRep.Uuid)
        });

        // 2. Abono a Bancos (salida real de dinero)
        poliza.Detalles.Add(new PolizaDetalle
        {
            NumeroPartida = partida++,
            CuentaId = cuentaBancoId,
            ConceptoPartida = "Dispersión bancaria amparada en REP",
            Debe = 0m,
            Haber = totalLiquidado,
            UuidCfdi = Guid.Parse(cfdiRep.Uuid)
        });

        // 3. Reclasificación automática de IVA a efectivamente pagado
        if (totalIvaEfectivo > 0m)
        {
            poliza.Detalles.Add(new PolizaDetalle
            {
                NumeroPartida = partida++,
                CuentaId = CuentaIvaAcreditablePagado,
                ConceptoPartida = "IVA acreditable liquidado en flujo",
                Debe = totalIvaEfectivo,
                Haber = 0m,
                UuidCfdi = Guid.Parse(cfdiRep.Uuid)
            });

            poliza.Detalles.Add(new PolizaDetalle
            {
                NumeroPartida = partida++,
                CuentaId = CuentaIvaPendienteAcreditar,
                ConceptoPartida = "Cancelación IVA diferido por pago",
                Debe = 0m,
                Haber = totalIvaEfectivo,
                UuidCfdi = Guid.Parse(cfdiRep.Uuid)
            });
        }

        poliza.ValidarPartidaDoble();
        return poliza;
    }
}
```

## 3. Servicio de Inspección Continua de EFOS (Artículo 69-B del CFF)

```csharp
namespace SistemaContable.Infrastructure.Services;

using Microsoft.EntityFrameworkCore;
using SistemaContable.Domain.Entities;

public record ResultadoValidacionFiscal(
    bool EsRiesgoCritico,
    string Rfc,
    string? SituacionContribuyente,
    string? FechaPublicacionDof
);

public class EfosWatcherService
{
    private readonly DbContext _context;

    public EfosWatcherService(DbContext context)
    {
        _context = context;
    }

    public async Task<ResultadoValidacionFiscal> ValidarRfcAsync(string rfc, CancellationToken ct = default)
    {
        // Consulta indexada sobre la lista negra consolidada del SAT
        var efo = await _context.Set<EfoListaNegra>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Rfc == rfc.ToUpperInvariant(), ct);

        if (efo == null || efo.Situacion == "Desvirtuado")
        {
            return new ResultadoValidacionFiscal(false, rfc, null, null);
        }

        return new ResultadoValidacionFiscal(
            EsRiesgoCritico: true,
            Rfc: rfc,
            SituacionContribuyente: efo.Situacion, // "Presunto" o "Definitivo"
            FechaPublicacionDof: efo.FechaPublicacionDof.ToString("yyyy-MM-dd")
        );
    }
}

public class EfoListaNegra
{
    public required string Rfc { get; set; }
    public required string NombreRazonSocial { get; set; }
    public required string Situacion { get; set; } // Presunto, Definitivo, Desvirtuado, Sentencia Favorable
    public DateOnly FechaPublicacionDof { get; set; }
}
```
