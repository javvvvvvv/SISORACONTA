using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Distributed;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace SistemaContable.Api.Services;

public class BanxicoClientService
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _db;
    private readonly ILogger<BanxicoClientService> _logger;
    private readonly IDistributedCache _cache;
    private readonly string _token;

    public BanxicoClientService(HttpClient httpClient, AppDbContext db, ILogger<BanxicoClientService> logger, IConfiguration config, IDistributedCache cache)
    {
        _httpClient = httpClient;
        _db = db;
        _logger = logger;
        _cache = cache;
        _token = config["Banxico:Token"] ?? "dummy-token";
    }

    /// <summary>
    /// Extrae el tipo de cambio FIX para USD (SF43718)
    /// </summary>
    public async Task<decimal> ExtraerTipoCambioFixMensualAsync(DateOnly fecha)
    {
        var cacheKey = $"banxico:fix:usd:{fecha:yyyy-MM-dd}";
        var cachedVal = await _cache.GetStringAsync(cacheKey);
        if (!string.IsNullOrEmpty(cachedVal) && decimal.TryParse(cachedVal, out var parsedCache))
        {
            return parsedCache;
        }

        var tipoCambioExistente = await _db.TiposCambio
            .Where(tc => tc.MonedaId == "USD" && tc.Fecha == fecha)
            .FirstOrDefaultAsync();

        if (tipoCambioExistente != null)
        {
            await _cache.SetStringAsync(cacheKey, tipoCambioExistente.ValorFIX.ToString());
            return tipoCambioExistente.ValorFIX;
        }

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"https://www.banxico.org.mx/SieAPIRest/series/SF43718/datos/{fecha:yyyy-MM-dd}/{fecha:yyyy-MM-dd}");
            request.Headers.Add("Bmx-Token", _token);
            request.Headers.Add("Accept", "application/json");

            var response = await _httpClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(content);
                var series = doc.RootElement.GetProperty("bmx").GetProperty("series");
                var datos = series[0].GetProperty("datos");
                var datoStr = datos[0].GetProperty("dato").GetString();

                if (decimal.TryParse(datoStr, out var valorFix))
                {
                    _db.TiposCambio.Add(new TipoCambio
                    {
                        MonedaId = "USD",
                        Fecha = fecha,
                        ValorFIX = valorFix
                    });
                    await _db.SaveChangesAsync();
                    await _cache.SetStringAsync(cacheKey, valorFix.ToString());
                    return valorFix;
                }
            }
            throw new InvalidOperationException($"Error consultando API Banxico: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falló la extracción del tipo de cambio desde Banxico.");
            return 20.00m; 
        }
    }
}
