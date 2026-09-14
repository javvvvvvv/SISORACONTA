using System;

namespace SistemaContable.Api.Services;

public class CufinCucaHistorico
{
    public int Ejercicio { get; set; }
    public decimal SaldoInicialCufin { get; set; }
    public decimal SaldoInicialCuca { get; set; }
    public decimal UfinEjercicio { get; set; }
    public decimal AportacionesCapital { get; set; }
    public decimal DividendosPagados { get; set; }
    public decimal ReduccionesCapital { get; set; }
    public decimal FactorActualizacion { get; set; }
    public decimal SaldoActualizadoCufin { get; set; }
    public decimal SaldoActualizadoCuca { get; set; }
}

public class CufinCucaService
{
    public CufinCucaHistorico CalcularActualizacionAnual(
        int ejercicio,
        decimal saldoAnteriorCufin,
        decimal saldoAnteriorCuca,
        decimal inpcDiciembreActual,
        decimal inpcDiciembreAnterior,
        decimal ufin,
        decimal aportaciones,
        decimal dividendos,
        decimal reducciones)
    {
        var factor = inpcDiciembreAnterior > 0 ? Math.Round(inpcDiciembreActual / inpcDiciembreAnterior, 4) : 1;

        var result = new CufinCucaHistorico
        {
            Ejercicio = ejercicio,
            SaldoInicialCufin = saldoAnteriorCufin,
            SaldoInicialCuca = saldoAnteriorCuca,
            FactorActualizacion = factor,
            UfinEjercicio = ufin,
            AportacionesCapital = aportaciones,
            DividendosPagados = dividendos,
            ReduccionesCapital = reducciones
        };

        // CUFIN = (Saldo Anterior * Factor) + UFIN - Dividendos
        result.SaldoActualizadoCufin = Math.Round((saldoAnteriorCufin * factor) + ufin - dividendos, 2);
        
        // CUCA = (Saldo Anterior * Factor) + Aportaciones - Reducciones
        result.SaldoActualizadoCuca = Math.Round((saldoAnteriorCuca * factor) + aportaciones - reducciones, 2);

        return result;
    }
}
