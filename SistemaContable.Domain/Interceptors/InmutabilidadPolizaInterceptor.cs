using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Infrastructure.Interceptors;

public class InmutabilidadPolizaInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null) return ValueTask.FromResult(result);

        foreach (var entry in context.ChangeTracker.Entries<Poliza>())
        {
            if (entry.State == EntityState.Modified || entry.State == EntityState.Deleted)
            {
                var estadoOriginal = (EstadoPoliza)entry.OriginalValues[nameof(Poliza.Estado)]!;
                if (estadoOriginal == EstadoPoliza.Posted || estadoOriginal == EstadoPoliza.Locked)
                {
                    // Si ya estaba asentada y no es una operación de bloqueo, impedir la alteración
                    var nuevoEstado = (EstadoPoliza)entry.CurrentValues[nameof(Poliza.Estado)]!;
                    if (entry.State == EntityState.Deleted || nuevoEstado != EstadoPoliza.Locked)
                    {
                        throw new InvalidOperationException(
                            $"Violación de inmutabilidad contable: La póliza con folio {entry.Entity.Folio} está asentada o cerrada y no puede ser editada ni eliminada físicamente.");
                    }
                }
            }
        }

        foreach (var entry in context.ChangeTracker.Entries<PolizaDetalle>())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified)
            {
                var poliza = entry.Entity.Poliza ?? context.Set<Poliza>().Find(entry.Entity.PolizaId);
                if (poliza != null && poliza.Estado == EstadoPoliza.Posted)
                {
                    var cuenta = entry.Entity.Cuenta ?? context.Set<CatCuenta>().Find(entry.Entity.CuentaId);
                    if (cuenta != null && 
                        (cuenta.CodigoCuenta.StartsWith("601.") || cuenta.CodigoCuenta.StartsWith("602.") || cuenta.CodigoCuenta.StartsWith("603.")))
                    {
                        if (string.IsNullOrWhiteSpace(entry.Entity.CentroCostosId))
                        {
                            throw new InvalidOperationException($"La cuenta de gastos {cuenta.CodigoCuenta} requiere obligatoriamente un CentroCostosId.");
                        }
                    }
                }
            }
        }

        return ValueTask.FromResult(result);
    }
}
