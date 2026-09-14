using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using SistemaContable.Api.Services;

namespace SistemaContable.Api.Middlewares;

public class IdempotencyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<IdempotencyMiddleware> _logger;

    public IdempotencyMiddleware(RequestDelegate next, ILogger<IdempotencyMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IDistributedCache cache, ITenantProvider tenantProvider)
    {
        // Solo aplica a metodos POST
        if (context.Request.Method != HttpMethods.Post)
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-Idempotency-Key", out var idempotencyKey))
        {
            await _next(context);
            return;
        }

        var tenantId = tenantProvider.TenantId;
        if (string.IsNullOrEmpty(tenantId))
        {
            await _next(context);
            return;
        }

        var cacheKey = $"idempotency:{tenantId}:{idempotencyKey}";
        var cachedResponse = await cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResponse))
        {
            _logger.LogInformation("Idempotency hit! Returning cached response for key: {Key}", cacheKey);
            var responseData = JsonSerializer.Deserialize<CachedResponse>(cachedResponse);
            
            context.Response.StatusCode = responseData!.StatusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(responseData.Body);
            return;
        }

        // Intercept the response
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        // Only cache successful responses
        if (context.Response.StatusCode is >= 200 and < 300)
        {
            responseBody.Seek(0, SeekOrigin.Begin);
            var bodyText = await new StreamReader(responseBody).ReadToEndAsync();
            responseBody.Seek(0, SeekOrigin.Begin);

            var toCache = new CachedResponse
            {
                StatusCode = context.Response.StatusCode,
                Body = bodyText
            };

            await cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(toCache), new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
            });
        }

        await responseBody.CopyToAsync(originalBodyStream);
    }
}

public class CachedResponse
{
    public int StatusCode { get; set; }
    public string Body { get; set; } = string.Empty;
}
