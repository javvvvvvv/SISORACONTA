using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SistemaContable.Tests;

public class ReportesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ReportesTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetBalanzaSat_RespondeEnMenosDe200ms()
    {
        // Warmup para ignorar el cold start (Inicialización de DI y EF Core)
        await _client.GetAsync("/api/reportes/balanza-sat?ejercicio=2026&mes=9&tipoEnvio=N");

        var sw = Stopwatch.StartNew();
        var response = await _client.GetAsync("/api/reportes/balanza-sat?ejercicio=2026&mes=9&tipoEnvio=N");
        sw.Stop();

        response.EnsureSuccessStatusCode();
        Assert.True(sw.ElapsedMilliseconds < 200, $"Tardó {sw.ElapsedMilliseconds}ms, que es mayor a 200ms.");
    }
}
