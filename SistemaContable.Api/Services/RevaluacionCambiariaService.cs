using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Api.Services;

public class RevaluacionItemResult
{
    public required string CuentaId { get; set; }
    public required string CuentaNombre { get; set; }
    public string MonedaId { get; set; } = "USD";
    public decimal SaldoExtranjero { get; set; }
    public decimal SaldoMxn { get; set; }
    public decimal TipoCambioFix { get; set; }
    public decimal SaldoRevaluadoMxn { get; set; }
    public decimal VariacionNeta { get; set; }
    public string CuentaComplementariaId { get; set; } = string.Empty;
}

public class RevaluacionCambiariaService
{
    private readonly AppDbContext _db;
    private readonly BanxicoClientService _banxico;
    private readonly ITenantProvider _tenant;

    public RevaluacionCambiariaService(AppDbContext db, BanxicoClientService banxico, ITenantProvider tenant)
    {
        _db = db;
        _banxico = banxico;
        _tenant = tenant;
    }

    public async Task<List<RevaluacionItemResult>> CalcularRevaluacionAsync(int ejercicio, int mes)
    {
        var tenantRfc = _tenant.TenantId;
        
        // Determinar el último día del mes
        var ultimoDiaMes = new DateOnly(ejercicio, mes, DateTime.DaysInMonth(ejercicio, mes));
        
        // Obtener TC FIX de cierre (SF43718)
        var tcFix = await _banxico.ExtraerTipoCambioFixMensualAsync(ultimoDiaMes);

        // Identificar cuentas en USD.
        // NIF B-15: 102.XX (Bancos), 105.XX (Clientes), 201.XX (Proveedores) en moneda extranjera
        var cuentasDivisa = await _db.CatCuentas
            .Where(c => c.EntidadRfc == tenantRfc && c.MonedaId == "USD")
            .ToListAsync();

        var resultados = new List<RevaluacionItemResult>();

        foreach (var cuentaExt in cuentasDivisa)
        {
            // Saldo nominal extranjero (asumiendo que los movimientos en estas cuentas guardan la divisa en debe/haber)
            // Para simplificar, acumulamos los movimientos
            var movimientosExt = await _db.PolizaDetalles
                .Include(pd => pd.Poliza)
                .Where(pd => pd.Poliza.EntidadRfc == tenantRfc && 
                             pd.Poliza.Ejercicio == ejercicio && 
                             pd.Poliza.Periodo <= mes &&
                             pd.CuentaId == cuentaExt.Id)
                .ToListAsync();

            var saldoExt = movimientosExt.Sum(m => m.Debe - m.Haber);
            // Si es de naturaleza acreedora (proveedores), invertimos el signo para la presentación
            if (cuentaExt.Naturaleza == 'A') saldoExt *= -1;

            if (saldoExt == 0) continue;

            // Encontrar la cuenta complementaria de balance (ej. 102.XX.YY) 
            // Buscamos una cuenta hija que sea complementaria, o si es la misma cuenta, 
            // el ERP guarda la complementaria en un campo. Asumiremos por regla que la 
            // complementaria comparte un sufijo o tiene un código de agrupación.
            // Para este ejemplo, buscaremos una subcuenta.
            var complementaria = await _db.CatCuentas
                .FirstOrDefaultAsync(c => c.CuentaPadreId == cuentaExt.Id && c.EntidadRfc == tenantRfc && c.MonedaId == "MXN");

            decimal saldoMxnComplementaria = 0m;
            if (complementaria != null)
            {
                var movsComp = await _db.PolizaDetalles
                    .Include(pd => pd.Poliza)
                    .Where(pd => pd.Poliza.EntidadRfc == tenantRfc && 
                                 pd.Poliza.Ejercicio == ejercicio && 
                                 pd.Poliza.Periodo <= mes &&
                                 pd.CuentaId == complementaria.Id)
                    .ToListAsync();
                    
                saldoMxnComplementaria = movsComp.Sum(m => m.Debe - m.Haber);
                if (cuentaExt.Naturaleza == 'A') saldoMxnComplementaria *= -1;
            }

            var saldoRevaluado = Math.Round(saldoExt * tcFix, 2);
            // El saldo Mxn Total histórico incluye la cuenta en USD (que es informativa o tiene el tc original) + complementaria.
            // Aquí simplificamos asumiendo que el saldoMxn es el acumulado de la complementaria.
            var saldoMxnHistoricoTotal = saldoMxnComplementaria;
            
            var variacion = saldoRevaluado - saldoMxnHistoricoTotal;

            resultados.Add(new RevaluacionItemResult
            {
                CuentaId = cuentaExt.Id.ToString(),
                CuentaNombre = cuentaExt.Nombre,
                MonedaId = cuentaExt.MonedaId,
                SaldoExtranjero = saldoExt,
                SaldoMxn = saldoMxnHistoricoTotal,
                TipoCambioFix = tcFix,
                SaldoRevaluadoMxn = saldoRevaluado,
                VariacionNeta = variacion,
                CuentaComplementariaId = complementaria?.Id.ToString() ?? ""
            });
        }

        return resultados;
    }

    public async Task<Poliza> GenerarPolizaRevaluacionAsync(int ejercicio, int mes, Guid userId, bool generarReversionA1erDiaHabil)
    {
        var tenantRfc = _tenant.TenantId;
        var variaciones = await CalcularRevaluacionAsync(ejercicio, mes);
        
        var poliza = new Poliza
        {
            EntidadRfc = tenantRfc,
            Ejercicio = ejercicio,
            Periodo = mes,
            Fecha = new DateOnly(ejercicio, mes, DateTime.DaysInMonth(ejercicio, mes)),
            Concepto = $"Poliza de fluctuación cambiaria y revaluación al mes {mes}/{ejercicio} s/NIF B-15",
            Tipo = TipoPoliza.Diario,
            CreadoPorUsuarioId = userId,
            Estado = EstadoPoliza.Draft
        };

        // Identificar cuentas de Resultados (Gastos / Productos Financieros)
        var ctaGanancia = await _db.CatCuentas.FirstOrDefaultAsync(c => c.CodigoCuenta == "701.01" && c.EntidadRfc == tenantRfc);
        var ctaPerdida = await _db.CatCuentas.FirstOrDefaultAsync(c => c.CodigoCuenta == "702.01" && c.EntidadRfc == tenantRfc);

        if (ctaGanancia == null || ctaPerdida == null)
            throw new Exception("No existen las cuentas 701.01 (Ganancia Cambiaria) o 702.01 (Pérdida Cambiaria) en el catálogo.");

        foreach (var v in variaciones)
        {
            if (v.VariacionNeta == 0) continue;
            
            if (string.IsNullOrEmpty(v.CuentaComplementariaId))
                throw new Exception($"La cuenta {v.CuentaNombre} no tiene cuenta complementaria en MXN asociada.");

            var complementariaGuid = Guid.Parse(v.CuentaComplementariaId);
            
            // Si la variación es positiva -> Ganancia.
            if (v.VariacionNeta > 0)
            {
                poliza.Detalles.Add(new PolizaDetalle { CuentaId = complementariaGuid, Debe = v.VariacionNeta, Haber = 0 });
                poliza.Detalles.Add(new PolizaDetalle { CuentaId = ctaGanancia.Id, Debe = 0, Haber = v.VariacionNeta });
            }
            else // Pérdida
            {
                var perdidaAbs = Math.Abs(v.VariacionNeta);
                poliza.Detalles.Add(new PolizaDetalle { CuentaId = ctaPerdida.Id, Debe = perdidaAbs, Haber = 0 });
                poliza.Detalles.Add(new PolizaDetalle { CuentaId = complementariaGuid, Debe = 0, Haber = perdidaAbs });
            }
        }

        if (poliza.Detalles.Any())
        {
            _db.Polizas.Add(poliza);
            await _db.SaveChangesAsync();
            
            // Crear contrapóliza?
            if (generarReversionA1erDiaHabil)
            {
                var dtReversion = new DateTime(ejercicio, mes, 1).AddMonths(1);
                var polizaReversion = new Poliza
                {
                    EntidadRfc = tenantRfc,
                    Ejercicio = dtReversion.Year,
                    Periodo = dtReversion.Month,
                    Fecha = DateOnly.FromDateTime(dtReversion),
                    Concepto = $"Reversión de fluctuación cambiaria del mes anterior",
                    Tipo = TipoPoliza.Diario,
                    CreadoPorUsuarioId = userId,
                    Estado = EstadoPoliza.Draft
                };

                foreach(var det in poliza.Detalles)
                {
                    polizaReversion.Detalles.Add(new PolizaDetalle { CuentaId = det.CuentaId, Debe = det.Haber, Haber = det.Debe });
                }
                
                _db.Polizas.Add(polizaReversion);
                await _db.SaveChangesAsync();
            }
        }

        return poliza;
    }
}
