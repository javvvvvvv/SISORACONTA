using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;

namespace SistemaContable.Infrastructure.Services;

public record ResultadoValidacionFiscal(
    bool EsRiesgoCritico,
    string Rfc,
    string? SituacionContribuyente,
    string? FechaPublicacionDof
);

public class EfosWatcherService
{
    private readonly AppDbContext _context;
    private readonly IDistributedCache _cache;

    public EfosWatcherService(AppDbContext context, IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<ResultadoValidacionFiscal> ValidarRfcAsync(string rfc, CancellationToken ct = default)
    {
        var cacheKey = $"efos:{rfc.ToUpperInvariant()}";
        var cached = await _cache.GetStringAsync(cacheKey, ct);
        if (!string.IsNullOrEmpty(cached))
        {
            return JsonSerializer.Deserialize<ResultadoValidacionFiscal>(cached)!;
        }

        // Consulta indexada sobre la lista negra consolidada del SAT
        var efo = await _context.Set<EfoListaNegra>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Rfc == rfc.ToUpperInvariant(), ct);

        ResultadoValidacionFiscal result;

        if (efo == null || efo.Situacion == "Desvirtuado")
        {
            result = new ResultadoValidacionFiscal(false, rfc, null, null);
        }
        else
        {
            result = new ResultadoValidacionFiscal(
                EsRiesgoCritico: true,
                Rfc: rfc,
                SituacionContribuyente: efo.Situacion, // "Presunto" o "Definitivo"
                FechaPublicacionDof: efo.FechaPublicacionDof.ToString("yyyy-MM-dd")
            );
        }

        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(result), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = System.TimeSpan.FromHours(24)
        }, ct);

        return result;
    }
}
