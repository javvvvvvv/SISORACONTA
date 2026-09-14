using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Api.Services;

public class ContabilidadElectronicaXmlService
{
    private readonly AppDbContext _db;
    private readonly ITenantProvider _tenantProvider;

    public ContabilidadElectronicaXmlService(AppDbContext db, ITenantProvider tenantProvider)
    {
        _db = db;
        _tenantProvider = tenantProvider;
    }

    public async Task<(string XmlContent, List<string> Warnings)> GenerarPolizasXmlAsync(int ejercicio, int mes, string tipoSolicitud, string numOrdenNumTramite)
    {
        var rfc = _tenantProvider.TenantId;
        var warnings = new List<string>();

        var polizas = await _db.Polizas
            .Include(p => p.Detalles)
            .Where(p => p.EntidadRfc == rfc && p.Ejercicio == ejercicio && p.Periodo == mes)
            .ToListAsync();

        XNamespace nsPLZ = "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo";
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

        var root = new XElement(nsPLZ + "Polizas",
            new XAttribute("Version", "1.3"),
            new XAttribute("RFC", rfc),
            new XAttribute("Mes", mes.ToString("D2")),
            new XAttribute("Anio", ejercicio.ToString()),
            new XAttribute("TipoSolicitud", tipoSolicitud),
            new XAttribute(XNamespace.Xmlns + "PLZ", nsPLZ.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xsi", xsi.NamespaceName),
            new XAttribute(xsi + "schemaLocation", "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo/PolizasPeriodo_1_3.xsd")
        );

        if (tipoSolicitud == "AF" || tipoSolicitud == "FC")
        {
            if (string.IsNullOrEmpty(numOrdenNumTramite))
                warnings.Add("Falta Número de Orden.");
            else
                root.Add(new XAttribute("NumOrden", numOrdenNumTramite));
        }
        else if (tipoSolicitud == "DE" || tipoSolicitud == "CO")
        {
            if (string.IsNullOrEmpty(numOrdenNumTramite))
                warnings.Add("Falta Número de Trámite.");
            else
                root.Add(new XAttribute("NumTramite", numOrdenNumTramite));
        }

        foreach (var poliza in polizas)
        {
            var pNode = new XElement(nsPLZ + "Poliza",
                new XAttribute("NumUnIdenPol", poliza.Folio.ToString()),
                new XAttribute("Fecha", poliza.Fecha.ToString("yyyy-MM-dd")),
                new XAttribute("Concepto", poliza.Concepto)
            );

            foreach (var det in poliza.Detalles)
            {
                var trNode = new XElement(nsPLZ + "Transaccion",
                    new XAttribute("NumCta", det.CuentaId.ToString().Substring(0, 8)), // Mocking account format
                    new XAttribute("Concepto", det.ConceptoPartida ?? poliza.Concepto),
                    new XAttribute("Debe", det.Debe.ToString("F2")),
                    new XAttribute("Haber", det.Haber.ToString("F2")),
                    new XAttribute("Moneda", det.MonedaId ?? "MXN")
                );

                if (det.ImporteExtranjero > 0)
                {
                    trNode.Add(new XAttribute("TipCamb", det.TipoCambio.ToString("F4")));
                }

                if (det.UuidCfdi.HasValue)
                {
                    trNode.Add(new XElement(nsPLZ + "ComprNal",
                        new XAttribute("UUID_CFDI", det.UuidCfdi.Value.ToString().ToUpper()),
                        new XAttribute("MontoTotal", (det.Debe > 0 ? det.Debe : det.Haber).ToString("F2")),
                        new XAttribute("RFC", "XAXX010101000") // Mocked RFC
                    ));
                }

                // If it's a payment, SAT expects Cheque or Transferencia
                if (poliza.Tipo == TipoPoliza.Egresos && det.Debe > 0)
                {
                    trNode.Add(new XElement(nsPLZ + "Transferencia",
                        new XAttribute("CtaOri", "01234567890"),
                        new XAttribute("BancoOriExt", "002"),
                        new XAttribute("CtaDest", "09876543210"),
                        new XAttribute("BancoDestExt", "012"),
                        new XAttribute("Fecha", poliza.Fecha.ToString("yyyy-MM-dd")),
                        new XAttribute("Monto", det.Debe.ToString("F2"))
                    ));
                    warnings.Add($"Advertencia: Faltan datos bancarios reales en la póliza {poliza.Folio} (usando mock).");
                }

                pNode.Add(trNode);
            }
            root.Add(pNode);
        }

        var doc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), root);
        return (DocToString(doc), warnings);
    }

    public async Task<(string XmlContent, List<string> Warnings)> GenerarAuxiliarCuentasXmlAsync(int ejercicio, int mes, string cuentaInicio, string cuentaFin)
    {
        var rfc = _tenantProvider.TenantId;
        var warnings = new List<string>();

        XNamespace nsAUX = "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/AuxiliarCtas";
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

        var root = new XElement(nsAUX + "AuxiliarCtas",
            new XAttribute("Version", "1.3"),
            new XAttribute("RFC", rfc),
            new XAttribute("Mes", mes.ToString("D2")),
            new XAttribute("Anio", ejercicio.ToString()),
            new XAttribute("TipoSolicitud", "AF"),
            new XAttribute(XNamespace.Xmlns + "AUX", nsAUX.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xsi", xsi.NamespaceName),
            new XAttribute(xsi + "schemaLocation", "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/AuxiliarCtas http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/AuxiliarCtas/AuxiliarCtas_1_3.xsd")
        );
        root.Add(new XAttribute("NumOrden", "ABC1234567/89"));

        // Mock 1 cuenta para ejemplo
        var cuentaNode = new XElement(nsAUX + "Cuenta",
            new XAttribute("NumCta", cuentaInicio),
            new XAttribute("DesCta", "Bancos Nacionales"),
            new XAttribute("SaldoIni", "10000.00"),
            new XAttribute("SaldoFin", "15000.00")
        );

        cuentaNode.Add(new XElement(nsAUX + "DetalleAux",
            new XAttribute("Fecha", new DateOnly(ejercicio, mes, 1).ToString("yyyy-MM-dd")),
            new XAttribute("NumUnIdenPol", "1"),
            new XAttribute("Concepto", "Traspaso de fondos"),
            new XAttribute("Debe", "5000.00"),
            new XAttribute("Haber", "0.00")
        ));

        root.Add(cuentaNode);
        var doc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), root);
        return (DocToString(doc), warnings);
    }

    public async Task<(string XmlContent, List<string> Warnings)> GenerarAuxiliarFoliosXmlAsync(int ejercicio, int mes)
    {
        var rfc = _tenantProvider.TenantId;
        var warnings = new List<string>();

        XNamespace nsREP = "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/AuxiliarFolios";
        XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

        var root = new XElement(nsREP + "RepAuxFol",
            new XAttribute("Version", "1.3"),
            new XAttribute("RFC", rfc),
            new XAttribute("Mes", mes.ToString("D2")),
            new XAttribute("Anio", ejercicio.ToString()),
            new XAttribute("TipoSolicitud", "AF"),
            new XAttribute("NumOrden", "ABC1234567/89"),
            new XAttribute(XNamespace.Xmlns + "REP", nsREP.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "xsi", xsi.NamespaceName),
            new XAttribute(xsi + "schemaLocation", "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/AuxiliarFolios http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/AuxiliarFolios/AuxiliarFolios_1_3.xsd")
        );

        var detNode = new XElement(nsREP + "DetAuxFol",
            new XAttribute("NumUnIdenPol", "1"),
            new XAttribute("Fecha", new DateOnly(ejercicio, mes, 1).ToString("yyyy-MM-dd"))
        );
        detNode.Add(new XElement(nsREP + "ComprNal",
            new XAttribute("UUID_CFDI", Guid.NewGuid().ToString().ToUpper()),
            new XAttribute("MontoTotal", "5000.00"),
            new XAttribute("RFC", "XAXX010101000")
        ));

        root.Add(detNode);
        var doc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), root);
        return (DocToString(doc), warnings);
    }

    public List<string> ValidarXmlContraXsd(string xmlContent, string xsdContent)
    {
        var errors = new List<string>();
        try
        {
            var schemas = new XmlSchemaSet();
            using var xsdReader = XmlReader.Create(new StringReader(xsdContent));
            schemas.Add(null, xsdReader);

            var doc = XDocument.Parse(xmlContent);
            doc.Validate(schemas, (o, e) =>
            {
                errors.Add($"[{e.Severity}] {e.Message}");
            });
        }
        catch (Exception ex)
        {
            errors.Add($"Error crítico de validación: {ex.Message}");
        }
        return errors;
    }

    private string DocToString(XDocument doc)
    {
        using var stringWriter = new StringWriterWithEncoding(Encoding.UTF8);
        using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
        {
            doc.Save(xmlWriter);
        }
        return stringWriter.ToString();
    }
}

public class StringWriterWithEncoding : StringWriter
{
    private readonly Encoding _encoding;
    public StringWriterWithEncoding(Encoding encoding) { _encoding = encoding; }
    public override Encoding Encoding => _encoding;
}

public class ValidacionXsdRequest
{
    public string XmlContent { get; set; } = null!;
    public string XsdContent { get; set; } = null!;
}
