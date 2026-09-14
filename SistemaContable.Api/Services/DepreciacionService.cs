using System;
using System.Collections.Generic;
using SistemaContable.Domain.Entities;

namespace SistemaContable.Api.Services;

public record CalculoDepreciacionDto(
    Guid ActivoId,
    decimal DepreciacionContableMensual,
    decimal FactorActualizacion,
    decimal DeduccionFiscalAnual
);

public class DepreciacionService
{
    private readonly InpcProviderService _inpcProvider;

    public DepreciacionService(InpcProviderService inpcProvider)
    {
        _inpcProvider = inpcProvider;
    }

    public List<CalculoDepreciacionDto> CalcularCierre(IEnumerable<ActivoFijo> activos, int ejercicio, int mesCierre)
    {
        var resultados = new List<CalculoDepreciacionDto>();

        foreach (var activo in activos)
        {
            // CÁLCULO CONTABLE (NIF C-6) - Depreciación Lineal Mensual
            decimal depreciacionMensual = 0;
            if (activo.VidaUtilMeses > 0)
            {
                depreciacionMensual = (activo.MontoOriginalInversion - activo.ValorResidual) / activo.VidaUtilMeses;
                depreciacionMensual = Math.Round(depreciacionMensual, 2);
            }

            // CÁLCULO FISCAL (LISR) - Deducción anual e indexación INPC
            // Mitad de periodo de uso en el año:
            // Simplificación: asumimos uso todo el año, la mitad es el mes 6
            int mesMitadUso = 6;
            decimal inpcMitadPeriodo = _inpcProvider.ObtenerInpc(ejercicio, mesMitadUso);
            decimal inpcAdquisicion = _inpcProvider.ObtenerInpc(activo.FechaAdquisicion.Year, activo.FechaAdquisicion.Month);

            decimal factor = inpcMitadPeriodo / inpcAdquisicion;
            
            // LISR Art. 34 y CFF Art 20: Truncar factor a 4 decimales
            factor = Math.Truncate(factor * 10000m) / 10000m;

            decimal deduccionHistoricaAnual = activo.MontoOriginalInversion * activo.TasaFiscalAnual;
            decimal deduccionFiscalActualizada = Math.Round(deduccionHistoricaAnual * factor, 2);

            resultados.Add(new CalculoDepreciacionDto(
                activo.Id,
                depreciacionMensual,
                factor,
                deduccionFiscalActualizada
            ));
        }

        return resultados;
    }
}
