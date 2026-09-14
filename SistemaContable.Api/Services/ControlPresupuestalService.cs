using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Api.Services;

public record AnaliticaPresupuestoDto(
    string CentroCostosId,
    string CuentaId,
    decimal PresupuestoAutorizado,
    decimal GastoEjercido,
    decimal SaldoDisponible,
    string Estado
);

public class ControlPresupuestalService
{
    private readonly AppDbContext _db;

    public ControlPresupuestalService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AnaliticaPresupuestoDto> ObtenerEstadoSegmentadoAsync(int ejercicio, int mes, string centroCostosId, string cuentaId)
    {
        var presupuesto = await _db.Set<SistemaContable.Domain.Entities.PresupuestoCuenta>()
            .Where(p => p.Ejercicio == ejercicio && p.Mes == mes && p.CentroCostosId == centroCostosId && p.CuentaId == cuentaId)
            .SumAsync(p => p.MontoPresupuestado);

        var gasto = await _db.PolizaDetalles
            .Where(d => d.CentroCostosId == centroCostosId 
                     && d.Cuenta.CodigoCuenta == cuentaId // Asumiendo CuentaId es el código o mapeo directo
                     && d.Poliza.Fecha.Year == ejercicio 
                     && d.Poliza.Fecha.Month == mes 
                     && d.Poliza.Estado == EstadoPoliza.Posted)
            .SumAsync(d => d.Debe); // Gasto se refleja en los cargos (Debe)

        var disponible = presupuesto - gasto;
        var consumoPct = presupuesto > 0 ? (gasto / presupuesto) * 100 : 0;
        
        string estado = "Verde";
        if (consumoPct >= 100) estado = "Rojo";
        else if (consumoPct >= 80) estado = "Amarillo";

        return new AnaliticaPresupuestoDto(
            centroCostosId,
            cuentaId,
            presupuesto,
            gasto,
            disponible,
            estado
        );
    }

    public async Task ValidarSobreejercicioPreventivoAsync(int ejercicio, int mes, string centroCostosId, string cuentaId, decimal nuevoGasto)
    {
        var estadoActual = await ObtenerEstadoSegmentadoAsync(ejercicio, mes, centroCostosId, cuentaId);
        
        if (nuevoGasto > estadoActual.SaldoDisponible)
        {
            throw new InvalidOperationException(
                $"Alerta de sobreejercicio: El nuevo gasto de {nuevoGasto:C} excede el saldo disponible de {estadoActual.SaldoDisponible:C} para el Centro de Costos {centroCostosId}."
            );
        }
    }
}
