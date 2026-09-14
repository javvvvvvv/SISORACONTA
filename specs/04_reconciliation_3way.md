# Especificación: Motor de Conciliación de Tres Vías y Emparejamiento Algorítmico en C#

## 1. Arquitectura de Conciliación de Tres Vías

El módulo contrasta de forma sincrónica tres vectores de datos:
1. **Vector Bancario**: Extractos en formatos CSV, Excel, OFX o feeds directos de Open Banking.
2. **Vector Contable**: Pólizas asentadas en las subcuentas auxiliares de bancos (`102.XX`).
3. **Vector Fiscal**: Comprobantes digitales timbrados ante el SAT (CFDI 4.0 con complemento de pago REP 2.0).

## 2. Algoritmo de Emparejamiento por Calificación Ponderada en C#

```csharp
namespace SistemaContable.Application.Reconciliation;

public record MovimientoBancario(
    Guid Id,
    DateOnly Fecha,
    decimal Monto,
    string? ClaveRastreoSpei,
    string ConceptoBancario
);

public record PartidaContableBancos(
    Guid Id,
    DateOnly Fecha,
    decimal Monto,
    string? ReferenciaPóliza,
    string ConceptoPóliza,
    Guid? UuidFiscalVinculado
);

public record ScoreConciliacion(
    int TotalPuntos,
    bool EsAutoMatch,
    string Justificacion
);

public class MotorConciliacionService
{
    public ScoreConciliacion EvaluarCoincidencia(
        MovimientoBancario banco,
        PartidaContableBancos libro,
        decimal? montoCfdi = null)
    {
        int score = 0;
        var motivos = new List<string>();

        // 1. Coincidencia exacta de importe al centavo (50 puntos obligatorios)
        if (Math.Abs(banco.Monto - libro.Monto) == 0m)
        {
            score += 50;
            motivos.Add("Importe idéntico al centavo (+50)");
        }
        else
        {
            // Sin coincidencia de monto, el emparejamiento es inviable
            return new ScoreConciliacion(0, false, "Discrepancia en importes");
        }

        // 2. Ventana de tolerancia temporal (hasta 20 puntos)
        int diasDiferencia = Math.Abs(banco.Fecha.DayNumber - libro.Fecha.DayNumber);
        if (diasDiferencia == 0)
        {
            score += 20;
            motivos.Add("Fecha valor idéntica (+20)");
        }
        else if (diasDiferencia <= 3)
        {
            score += 15;
            motivos.Add($"Ventana temporal de {diasDiferencia} días hábiles (+15)");
        }

        // 3. Concordancia textual de referencia o clave SPEI (hasta 15 puntos)
        if (!string.IsNullOrEmpty(banco.ClaveRastreoSpei) &&
            banco.ClaveRastreoSpei.Equals(libro.ReferenciaPóliza, StringComparison.OrdinalIgnoreCase))
        {
            score += 15;
            motivos.Add("Clave de rastreo SPEI coincidente (+15)");
        }
        else if (CalcularSimilitudLevenshtein(banco.ConceptoBancario, libro.ConceptoPóliza) >= 0.80)
        {
            score += 10;
            motivos.Add("Alta similitud semántica en concepto (+10)");
        }

        // 4. Soporte fiscal CFDI cuadrado (15 puntos)
        if (montoCfdi.HasValue && montoCfdi.Value == banco.Monto && libro.UuidFiscalVinculado.HasValue)
        {
            score += 15;
            motivos.Add("CFDI 4.0 / REP validado ante el SAT y cuadrado (+15)");
        }

        // Umbrales de decisión
        bool esAutoMatch = score >= 95;

        return new ScoreConciliacion(
            TotalPuntos: score,
            EsAutoMatch: esAutoMatch,
            Justificacion: string.Join(", ", motivos)
        );
    }

    private double CalcularSimilitudLevenshtein(string s, string t)
    {
        if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(t)) return 0.0;
        int n = s.Length;
        int m = t.Length;
        int[,] d = new int[n + 1, m + 1];

        for (int i = 0; i <= n; d[i, 0] = i++) ;
        for (int j = 0; j <= m; d[0, j] = j++) ;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= m; j++)
            {
                int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;
                d[i, j] = Math.Min(
                    Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost);
            }
        }

        int maxLen = Math.Max(n, m);
        return 1.0 - ((double)d[n, m] / maxLen);
    }
}
```

## 3. Automatización de Asientos Bancarios Recurrentes

Al procesar extractos bancarios, el sistema identifica descripciones repetitivas mediante expresiones regulares (`Regex`):
- Patrones como `COM.*SPEI`, `MANEJO.*CUENTA`, `COMISION.*TPV`:
  - **Cargo**: `602.05 Gastos Financieros: Comisiones Bancarias`.
  - **Cargo**: `119.01 IVA Acreditable Pagado` (16% sobre comisión).
  - **Abono**: `102.XX Bancos` (por el importe total debitado).
- Ejecuta la póliza y concilia automáticamente en el mismo ciclo.
