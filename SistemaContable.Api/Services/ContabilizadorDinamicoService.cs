using System;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;
using SistemaContable.Infrastructure.Services;

namespace SistemaContable.Application.Services;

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
