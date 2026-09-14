using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Api.Services;

public class CierreEjercicioService
{
    private readonly AppDbContext _db;
    private readonly ITenantProvider _tenantProvider;
    private readonly TenantBackupService _backupService;

    public CierreEjercicioService(AppDbContext db, ITenantProvider tenantProvider, TenantBackupService backupService)
    {
        _db = db;
        _tenantProvider = tenantProvider;
        _backupService = backupService;
    }

    public async Task<List<string>> ValidarCierreAsync(int ejercicio)
    {
        var errores = new List<string>();
        
        // Paso 1: Pólizas en borrador
        var polizasBorrador = await _db.Polizas
            .Where(p => p.Ejercicio == ejercicio && p.Estado != EstadoPoliza.Locked && p.Estado != EstadoPoliza.Posted && p.Estado != EstadoPoliza.Reconciled)
            .AnyAsync();
            
        if (polizasBorrador)
        {
            errores.Add("Existen pólizas en borrador o no asentadas en el ejercicio.");
        }

        // Paso 2: Conciliación bancaria al 100% (Simulada para este caso si no hay indicador directo)
        // Check if there are un-reconciled bank moves? Usually just checked by business logic.

        return errores;
    }

    public async Task<Poliza> PrevisualizarPolizaCierreAsync(int ejercicio)
    {
        var tenantId = _tenantProvider.TenantId;
        if (string.IsNullOrEmpty(tenantId)) throw new InvalidOperationException("Tenant no configurado.");

        // Obtener cuentas de resultados
        var cuentasResultados = await _db.CatCuentas
            .Where(c => c.CodigoCuenta.StartsWith("4") || c.CodigoCuenta.StartsWith("5") || c.CodigoCuenta.StartsWith("6") || c.CodigoCuenta.StartsWith("7"))
            .ToListAsync();

        var cuentaIds = cuentasResultados.Select(c => c.Id).ToList();

        // Calcular saldos (Suma de debe y haber de las pólizas asentadas en el ejercicio)
        var movimientos = await _db.PolizaDetalles
            .Include(d => d.Poliza)
            .Where(d => d.Poliza.EntidadRfc == tenantId && d.Poliza.Ejercicio == ejercicio && cuentaIds.Contains(d.CuentaId) && (d.Poliza.Estado == EstadoPoliza.Posted || d.Poliza.Estado == EstadoPoliza.Reconciled))
            .GroupBy(d => d.CuentaId)
            .Select(g => new { CuentaId = g.Key, Debe = g.Sum(x => x.Debe), Haber = g.Sum(x => x.Haber) })
            .ToListAsync();

        var detalles = new List<PolizaDetalle>();
        decimal resultadoDelEjercicio = 0m;

        foreach (var mov in movimientos)
        {
            var saldoFinal = mov.Debe - mov.Haber;
            if (saldoFinal == 0) continue;

            if (saldoFinal > 0)
            {
                // Deudora: Abonar para dejar en cero
                detalles.Add(new PolizaDetalle
                {
                    CuentaId = mov.CuentaId,
                    Debe = 0,
                    Haber = saldoFinal
                });
                resultadoDelEjercicio -= saldoFinal;
            }
            else
            {
                // Acreedora: Cargar para dejar en cero
                detalles.Add(new PolizaDetalle
                {
                    CuentaId = mov.CuentaId,
                    Debe = Math.Abs(saldoFinal),
                    Haber = 0
                });
                resultadoDelEjercicio += Math.Abs(saldoFinal);
            }
        }

        // Cuenta de pérdidas y ganancias 305.01
        var cuentaPyG = await _db.CatCuentas.FirstOrDefaultAsync(c => c.CodigoCuenta == "305.01");
        if (cuentaPyG == null) throw new InvalidOperationException("La cuenta 305.01 no existe.");

        if (resultadoDelEjercicio > 0)
        {
            detalles.Add(new PolizaDetalle
            {
                CuentaId = cuentaPyG.Id,
                Debe = 0,
                Haber = resultadoDelEjercicio
            });
        }
        else if (resultadoDelEjercicio < 0)
        {
            detalles.Add(new PolizaDetalle
            {
                CuentaId = cuentaPyG.Id,
                Debe = Math.Abs(resultadoDelEjercicio),
                Haber = 0
            });
        }

        var polizaCierre = new Poliza
        {
            EntidadRfc = tenantId,
            Ejercicio = ejercicio,
            Periodo = 13,
            Tipo = TipoPoliza.Diario,
            Folio = 1,
            Fecha = new DateOnly(ejercicio, 12, 31),
            Concepto = "Cierre de Ejercicio",
            Detalles = detalles,
            Estado = EstadoPoliza.Draft
        };

        return polizaCierre;
    }

    public async Task EjecutarCierreAsync(int ejercicio, Guid userId)
    {
        var tenantId = _tenantProvider.TenantId;
        
        // 0. GENERAR SNAPSHOT PREVENTIVO AUTOMÁTICO (DRP)
        await _backupService.GenerarRespaldoAsync(tenantId);
        
        // 1. Generar póliza de cierre en periodo 13
        var polizaCierre = await PrevisualizarPolizaCierreAsync(ejercicio);
        polizaCierre.CreadoPorUsuarioId = userId;
        polizaCierre.Estado = EstadoPoliza.Posted; // Forzar Posted

        _db.Polizas.Add(polizaCierre);

        // 2. Aplicar estado Locked a todas las pólizas del ejercicio cerrado
        var polizasEjercicio = await _db.Polizas
            .Where(p => p.EntidadRfc == tenantId && p.Ejercicio == ejercicio)
            .ToListAsync();
            
        foreach (var p in polizasEjercicio)
        {
            p.Estado = EstadoPoliza.Locked;
        }

        // 3. Póliza de apertura (periodo 1, siguiente ejercicio)
        var cuentasBalance = await _db.CatCuentas
            .Where(c => c.CodigoCuenta.StartsWith("1") || c.CodigoCuenta.StartsWith("2") || c.CodigoCuenta.StartsWith("3"))
            .ToListAsync();
            
        var cuentasBalanceIds = cuentasBalance.Select(c => c.Id).ToList();

        // Obtener saldo real de cuentas de balance al periodo 13
        // Esto incluirá la póliza de cierre porque polizaCierre ya fue agregada al contexto!
        // Pero EF no computa sumas en memoria de lo agregado a menos que se guarde, o usamos la suma agregando el detalle.
        await _db.SaveChangesAsync(); // Guardamos primero para poder consultar SQL

        var saldosBalance = await _db.PolizaDetalles
            .Include(d => d.Poliza)
            .Where(d => d.Poliza.EntidadRfc == tenantId && d.Poliza.Ejercicio == ejercicio && cuentasBalanceIds.Contains(d.CuentaId))
            .GroupBy(d => d.CuentaId)
            .Select(g => new { CuentaId = g.Key, Debe = g.Sum(x => x.Debe), Haber = g.Sum(x => x.Haber) })
            .ToListAsync();

        var detallesApertura = new List<PolizaDetalle>();

        foreach (var s in saldosBalance)
        {
            var saldoFinal = s.Debe - s.Haber;
            if (saldoFinal == 0) continue;

            if (saldoFinal > 0)
            {
                detallesApertura.Add(new PolizaDetalle { CuentaId = s.CuentaId, Debe = saldoFinal, Haber = 0 });
            }
            else
            {
                detallesApertura.Add(new PolizaDetalle { CuentaId = s.CuentaId, Debe = 0, Haber = Math.Abs(saldoFinal) });
            }
        }

        var polizaApertura = new Poliza
        {
            EntidadRfc = tenantId,
            Ejercicio = ejercicio + 1,
            Periodo = 1,
            Tipo = TipoPoliza.Diario,
            Folio = 1,
            Fecha = new DateOnly(ejercicio + 1, 1, 1),
            Concepto = "Póliza de Apertura",
            Detalles = detallesApertura,
            Estado = EstadoPoliza.Posted,
            CreadoPorUsuarioId = userId
        };

        _db.Polizas.Add(polizaApertura);
        await _db.SaveChangesAsync();
    }
}
