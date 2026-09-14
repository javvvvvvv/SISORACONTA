using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;
using Xunit;

namespace SistemaContable.Tests;

public class MultiTenantTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MultiTenantTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptors = services.Where(d => 
                    d.ServiceType.FullName != null && 
                    (d.ServiceType.FullName.Contains("EntityFrameworkCore") || 
                     d.ServiceType.FullName.Contains("Npgsql"))).ToList();
                     
                foreach (var d in descriptors) services.Remove(d);
                services.RemoveAll(typeof(System.Data.Common.DbConnection));

                services.AddDbContext<AppDbContext>((sp, options) =>
                {
                    options.UseInMemoryDatabase("InMemoryDbForTesting");
                });
            });
        });
    }

    [Fact]
    public async Task MultiTenant_AislamientoDatos_RFC_AAA_NoVe_RFC_BBB()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            if (!await db.Polizas.AnyAsync())
            {
                db.Polizas.Add(new Poliza
                {
                    EntidadRfc = "RFC-AAA",
                    Concepto = "Poliza AAA",
                    Fecha = new DateOnly(2026, 9, 13)
                });
                db.Polizas.Add(new Poliza
                {
                    EntidadRfc = "RFC-BBB",
                    Concepto = "Poliza BBB",
                    Fecha = new DateOnly(2026, 9, 13)
                });
                await db.SaveChangesAsync();
            }
        }

        var client = _factory.CreateClient();

        var loginRes = await client.PostAsync("/api/auth/login", null);
        loginRes.EnsureSuccessStatusCode();
        var loginData = await loginRes.Content.ReadFromJsonAsync<LoginResponse>();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginData!.Token);
        client.DefaultRequestHeaders.Add("X-Tenant-RFC", "RFC-AAA");

        var resAaa = await client.GetAsync("/api/polizas/test-auth");
        resAaa.EnsureSuccessStatusCode();
        var polizasAaa = await resAaa.Content.ReadFromJsonAsync<List<PolizaDto>>();

        Assert.NotNull(polizasAaa);
        Assert.All(polizasAaa, p => Assert.Equal("RFC-AAA", p.EntidadRfc));

        client.DefaultRequestHeaders.Remove("X-Tenant-RFC");
        client.DefaultRequestHeaders.Add("X-Tenant-RFC", "RFC-BBB");

        var resBbb = await client.GetAsync("/api/polizas/test-auth");
        resBbb.EnsureSuccessStatusCode();
        var polizasBbb = await resBbb.Content.ReadFromJsonAsync<List<PolizaDto>>();

        Assert.NotNull(polizasBbb);
        Assert.All(polizasBbb, p => Assert.Equal("RFC-BBB", p.EntidadRfc));
        
        var switchReq = JsonContent.Create(new { RfcTarget = "RFC-CCC" });
        var switchRes = await client.PostAsync("/api/auth/switch-tenant", switchReq);
        Assert.Equal(HttpStatusCode.Forbidden, switchRes.StatusCode);
    }

    private class LoginResponse { public string Token { get; set; } = string.Empty; }
    private class PolizaDto { public string EntidadRfc { get; set; } = string.Empty; }
}
