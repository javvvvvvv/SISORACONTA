using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;

namespace SistemaContable.Api.Services;

public class AjusteAnualInflacionResult
{
    public int Ejercicio { get; set; }
    public decimal SaldoPromedioAnualCreditos { get; set; }
    public decimal SaldoPromedioAnualDeudas { get; set; }
    public decimal Diferencia { get; set; }
    public decimal FactorAjusteAnual { get; set; }
    public decimal AjusteAnualPorInflacion { get; set; }
    public string TipoAjuste { get; set; } = string.Empty; // "Acumulable" o "Deducible"
    public List<decimal> PromediosMensualesCreditos { get; set; } = new();
    public List<decimal> PromediosMensualesDeudas { get; set; } = new();
}

public class AjusteAnualInflacionService
{
    private readonly AppDbContext _db;

    public AjusteAnualInflacionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AjusteAnualInflacionResult> CalcularAjusteAnualAsync(string tenantRfc, int ejercicio, decimal inpcDiciembreUltimoMes, decimal inpcDiciembreAnterior)
    {
        var result = new AjusteAnualInflacionResult { Ejercicio = ejercicio };

        // Dummy logic to calculate INPC factor: (INPC Dic Ejercicio / INPC Dic Anterior) - 1
        decimal factorAjuste = 0;
        if (inpcDiciembreAnterior > 0)
        {
            factorAjuste = Math.Round((inpcDiciembreUltimoMes / inpcDiciembreAnterior) - 1, 4);
        }
        result.FactorAjusteAnual = factorAjuste;

        // Obtain accounting entries for the year.
        // We simulate reading monthly balances for Credits (Banks 102, Clients 105, Debtors 107)
        // and Debts (Suppliers 201, Creditors 205, Loans 211).
        
        var codigosCreditos = new[] { "102", "105", "107" };
        var codigosDeudas = new[] { "201", "205", "211" };

        decimal sumaCreditos = 0;
        decimal sumaDeudas = 0;

        for (int mes = 1; mes <= 12; mes++)
        {
            // Simplification: In a real scenario we'd take the final balance of each month from Mayor.
            // Here we aggregate historical movements up to that month.
            decimal saldoCreditosMes = await CalcularSaldoPromedioMensual(tenantRfc, ejercicio, mes, codigosCreditos);
            decimal saldoDeudasMes = await CalcularSaldoPromedioMensual(tenantRfc, ejercicio, mes, codigosDeudas);

            result.PromediosMensualesCreditos.Add(saldoCreditosMes);
            result.PromediosMensualesDeudas.Add(saldoDeudasMes);

            sumaCreditos += saldoCreditosMes;
            sumaDeudas += saldoDeudasMes;
        }

        result.SaldoPromedioAnualCreditos = Math.Round(sumaCreditos / 12, 2);
        result.SaldoPromedioAnualDeudas = Math.Round(sumaDeudas / 12, 2);

        if (result.SaldoPromedioAnualDeudas > result.SaldoPromedioAnualCreditos)
        {
            result.Diferencia = result.SaldoPromedioAnualDeudas - result.SaldoPromedioAnualCreditos;
            result.TipoAjuste = "Acumulable"; // Inflación sobre deudas genera ingreso fiscal
        }
        else
        {
            result.Diferencia = result.SaldoPromedioAnualCreditos - result.SaldoPromedioAnualDeudas;
            result.TipoAjuste = "Deducible"; // Inflación sobre créditos genera deducción fiscal
        }

        result.AjusteAnualPorInflacion = Math.Round(result.Diferencia * factorAjuste, 2);

        return result;
    }

    private async Task<decimal> CalcularSaldoPromedioMensual(string tenantRfc, int ejercicio, int mes, string[] prefijosCuentas)
    {
        // En una implementación real, calcularíamos saldo diario y lo dividiríamos entre días del mes.
        // Simularemos tomando el total de cargos y abonos hasta ese mes.
        var matchingCuentas = await _db.CatCuentas
            .Where(c => c.EntidadRfc == tenantRfc)
            .ToListAsync();
        var matchingCuentaIds = matchingCuentas
            .Where(c => c.CodigoAgrupadorSat != null && prefijosCuentas.Any(p => c.CodigoAgrupadorSat.StartsWith(p)))
            .Select(c => c.Id)
            .ToList();

        var totalMovimientos = await _db.PolizaDetalles
            .Include(d => d.Poliza)
            .Where(d => d.Poliza.EntidadRfc == tenantRfc && 
                        d.Poliza.Ejercicio == ejercicio && 
                        d.Poliza.Periodo <= mes &&
                        matchingCuentaIds.Contains(d.CuentaId))
            .SumAsync(d => d.Debe - d.Haber);
            
        // Los créditos son naturaleza deudora (Debe-Haber > 0). Las deudas son acreedoras (Haber-Debe > 0)
        // Como mandamos prefijos separados, tomamos el valor absoluto o lo manejamos adecuadamente.
        return Math.Abs(totalMovimientos); 
    }
}
