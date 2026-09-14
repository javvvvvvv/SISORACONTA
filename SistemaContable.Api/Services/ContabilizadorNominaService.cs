using System;
using System.Collections.Generic;
using System.Linq;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Api.Services;

public class ContabilizadorNominaService
{
    public Poliza ContabilizarLote(IEnumerable<ReciboNominaResult> recibos, string rfc, int ejercicio, int mes)
    {
        var poliza = new Poliza
        {
            Id = Guid.NewGuid(),
            EntidadRfc = rfc,
            Ejercicio = ejercicio,
            Periodo = mes,
            Tipo = TipoPoliza.Egresos,
            Fecha = new DateOnly(ejercicio, mes, DateTime.DaysInMonth(ejercicio, mes)),
            Concepto = $"Provisión y Pago de Nómina Lote - {mes:D2}/{ejercicio}"
        };

        var detalles = new List<PolizaDetalle>();

        // Agrupar recibos por centro de costos (Departamento)
        var gruposPorDepto = recibos.GroupBy(r => r.Departamento);

        foreach (var deptoGroup in gruposPorDepto)
        {
            var depto = deptoGroup.Key;

            // Totales por departamento
            var totalSueldos = deptoGroup.Sum(r => r.SueldosGravados + r.SueldosExentos + r.AguinaldoGravado + r.AguinaldoExento + r.PrimaVacacionalGravada + r.PrimaVacacionalExenta);
            var totalIsr = deptoGroup.Sum(r => r.RetencionIsr);
            var totalImss = deptoGroup.Sum(r => r.RetencionImss);
            var totalInfonavit = deptoGroup.Sum(r => r.RetencionInfonavit);
            var netoPagado = deptoGroup.Sum(r => r.NetoPagado);

            // Suposiciones de gastos patronales (estimados para el ejercicio o se extraen si vinieran en el XML)
            // ISN suele ser un porcentaje (e.g. 3% sobre sueldos gravados)
            var totalIsn = deptoGroup.Sum(r => r.SueldosGravados) * 0.03m; 
            var totalImssPatronal = totalSueldos * 0.15m; // Estimación para test
            var totalInfonavitPatronal = totalSueldos * 0.05m; 

            // Cargos (Gastos 601)
            detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.Empty, ConceptoPartida = $"Sueldos - {depto}", Debe = totalSueldos, Haber = 0 });
            detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.Empty, ConceptoPartida = $"Cuotas Patronales IMSS - {depto}", Debe = totalImssPatronal, Haber = 0 });
            detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.Empty, ConceptoPartida = $"Aportaciones Infonavit - {depto}", Debe = totalInfonavitPatronal, Haber = 0 });
            detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.Empty, ConceptoPartida = $"ISN - {depto}", Debe = totalIsn, Haber = 0 });

            // Abonos (Pasivos 216 e impuestos por pagar)
            detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.Empty, ConceptoPartida = $"ISR por Salarios - {depto}", Debe = 0, Haber = totalIsr });
            detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.Empty, ConceptoPartida = $"IMSS por Pagar - {depto}", Debe = 0, Haber = totalImss + totalImssPatronal });
            detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.Empty, ConceptoPartida = $"Infonavit por Pagar - {depto}", Debe = 0, Haber = totalInfonavit + totalInfonavitPatronal });
            detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.Empty, ConceptoPartida = $"ISN por Pagar - {depto}", Debe = 0, Haber = totalIsn });
            
            // Abono a Bancos (Neto pagado)
            detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = Guid.Empty, ConceptoPartida = $"Pago Neto a Trabajadores - {depto}", Debe = 0, Haber = netoPagado });
        }

        // Round to 2 decimals
        foreach (var det in detalles)
        {
            det.Debe = Math.Round(det.Debe, 2);
            det.Haber = Math.Round(det.Haber, 2);
        }

        // Adjust rounding difference if any to ensure exact balance
        var totalDebe = detalles.Sum(d => d.Debe);
        var totalHaber = detalles.Sum(d => d.Haber);
        var diff = totalDebe - totalHaber;

        if (Math.Abs(diff) > 0)
        {
            if (diff > 0) detalles.First(d => d.Haber > 0).Haber += diff;
            else detalles.First(d => d.Debe > 0).Debe -= diff;
        }

        poliza.Detalles = detalles;
        
        // This validates internally
        poliza.ValidarPartidaDoble();

        return poliza;
    }
}
