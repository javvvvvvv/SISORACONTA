using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;

namespace SistemaContable.Api.Services;

public class SatAuditorWorkerService : BackgroundService
{
    private readonly ILogger<SatAuditorWorkerService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly TimeSpan _period = TimeSpan.FromHours(12);

    public SatAuditorWorkerService(ILogger<SatAuditorWorkerService> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("SatAuditorWorkerService ha iniciado.");

        // Para evitar que corra inmediatamente y bloquee el inicio en dev
        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await AuditarMetadatosSatAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico durante la auditoría del SAT.");
            }

            await Task.Delay(_period, stoppingToken);
        }
    }

    private async Task AuditarMetadatosSatAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Iniciando escaneo de discrepancias SAT...");
        using var scope = _serviceProvider.CreateScope();
        
        // No inyectamos tenantProvider porque este es un worker global.
        // Consultamos directo con IgnoreQueryFilters para barrer todas las empresas
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var rfcs = await db.Polizas.IgnoreQueryFilters().Select(p => p.EntidadRfc).Distinct().ToListAsync(stoppingToken);

        foreach (var rfc in rfcs)
        {
            _logger.LogInformation($"Auditando empresa {rfc}...");

            var cfdis = await db.Cfdis.IgnoreQueryFilters()
                .Where(c => c.EntidadRfc == rfc)
                .ToListAsync(stoppingToken);

            var detallesConCfdi = await db.PolizaDetalles.IgnoreQueryFilters()
                .Include(pd => pd.Poliza)
                .Where(pd => pd.Poliza.EntidadRfc == rfc && pd.UuidCfdi != null)
                .ToListAsync(stoppingToken);
                
            var retencionAccounts = await db.CatCuentas.IgnoreQueryFilters()
                .Where(c => c.EntidadRfc == rfc && c.CodigoCuenta.StartsWith("216."))
                .Select(c => c.Id)
                .ToListAsync(stoppingToken);

            foreach (var cfdi in cfdis)
            {
                // 1. Cancelaciones no reflejadas
                if (cfdi.EstatusSat == "Cancelado")
                {
                    var polizaVinculada = detallesConCfdi.FirstOrDefault(pd => pd.UuidCfdi == cfdi.Uuid);
                    if (polizaVinculada != null)
                    {
                        await RegistrarDiscrepanciaAsync(db, rfc, cfdi, "CancelacionesNoReflejadas", 
                            $"CFDI {cfdi.Uuid} cancelado en SAT pero la póliza {polizaVinculada.Poliza.Folio} sigue activa.");
                    }
                }

                // 2. Comprobantes huérfanos
                if (cfdi.EstatusSat == "Vigente")
                {
                    var estaContabilizado = detallesConCfdi.Any(pd => pd.UuidCfdi == cfdi.Uuid);
                    if (!estaContabilizado)
                    {
                        await RegistrarDiscrepanciaAsync(db, rfc, cfdi, "ComprobantesHuerfanos", 
                            $"CFDI {cfdi.Uuid} vigente en SAT no tiene póliza asociada.");
                    }
                }

                // 3. Inconsistencia PUE vs flujo
                // Simulado: si es PUE pero no tiene póliza en el mismo mes de emisión
                if (cfdi.MetodoPago == "PUE" && cfdi.EstatusSat == "Vigente")
                {
                    var polizaDePago = detallesConCfdi.FirstOrDefault(pd => pd.UuidCfdi == cfdi.Uuid && pd.Poliza.Tipo == SistemaContable.Domain.Enums.TipoPoliza.Egresos);
                    if (polizaDePago != null && polizaDePago.Poliza.Fecha.Month != cfdi.FechaEmision.Month)
                    {
                        await RegistrarDiscrepanciaAsync(db, rfc, cfdi, "InconsistenciaMetodoPago", 
                            $"CFDI PUE {cfdi.Uuid} fue pagado en mes diferente a la emisión ({polizaDePago.Poliza.Fecha:yyyy-MM}).");
                    }
                }

                // 4. Discrepancia retenciones
                if (cfdi.RetencionesIsr > 0 || cfdi.RetencionesIva > 0)
                {
                    var polizasRelacionadas = detallesConCfdi.Where(pd => pd.UuidCfdi == cfdi.Uuid).ToList();
                    var abonosRetenciones = polizasRelacionadas
                        .Where(pd => retencionAccounts.Contains(pd.CuentaId))
                        .Sum(pd => pd.Haber - pd.Debe); // Pasivo aumenta con abono

                    if (abonosRetenciones != (cfdi.RetencionesIsr + cfdi.RetencionesIva))
                    {
                        await RegistrarDiscrepanciaAsync(db, rfc, cfdi, "DiscrepanciaRetenciones", 
                            $"Retenciones XML = {(cfdi.RetencionesIsr + cfdi.RetencionesIva)}, Acumulado Contable = {abonosRetenciones}");
                    }
                }
            }
        }
        
        await db.SaveChangesAsync(stoppingToken);
        _logger.LogInformation("Auditoría SAT finalizada.");
    }

    private async Task RegistrarDiscrepanciaAsync(AppDbContext db, string rfc, Cfdi cfdi, string categoria, string detalle)
    {
        var existe = await db.DiscrepanciasFiscales.IgnoreQueryFilters()
            .AnyAsync(d => d.EntidadRfc == rfc && d.UuidCfdi == cfdi.Uuid && d.Categoria == categoria && d.Estatus == "Abierta");
            
        if (!existe)
        {
            db.DiscrepanciasFiscales.Add(new DiscrepanciaFiscal
            {
                EntidadRfc = rfc,
                Ejercicio = cfdi.FechaEmision.Year,
                Mes = cfdi.FechaEmision.Month,
                Categoria = categoria,
                UuidCfdi = cfdi.Uuid,
                Detalles = detalle,
                Estatus = "Abierta"
            });
        }
    }
}
