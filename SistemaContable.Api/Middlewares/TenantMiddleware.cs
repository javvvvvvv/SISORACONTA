using Microsoft.AspNetCore.Http;
using SistemaContable.Api.Services;
using System.Threading.Tasks;

namespace SistemaContable.Api.Middlewares;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantProvider tenantProvider)
    {
        if (context.Request.Headers.TryGetValue("X-Tenant-RFC", out var tenantId))
        {
            tenantProvider.SetTenantId(tenantId.ToString());
        }

        await _next(context);
    }
}
