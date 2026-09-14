using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using SistemaContable.Api.Data;
using SistemaContable.Api.Services;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;
using Microsoft.Extensions.Configuration;
using SistemaContable.Infrastructure.Interceptors;

namespace SistemaContable.Tests.Services;

public class RevaluacionCambiariaServiceTests : IDisposable
{
    private AppDbContext _db;
    private Mock<ITenantProvider> _mockTenantProvider;
    private BanxicoClientService _banxicoService;
    private RevaluacionCambiariaService _service;
    private const string TenantRfc = "TEST010101TST";

    public RevaluacionCambiariaServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .AddInterceptors(new InmutabilidadPolizaInterceptor())
            .Options;

        _mockTenantProvider = new Mock<ITenantProvider>();
        _mockTenantProvider.Setup(t => t.TenantId).Returns(TenantRfc);

        _db = new AppDbContext(options, new InmutabilidadPolizaInterceptor(), _mockTenantProvider.Object);
        
        var mockLogger = new Mock<ILogger<BanxicoClientService>>();
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["Banxico:Token"]).Returns("dummy-token");

        var httpClient = new System.Net.Http.HttpClient();
        
        _banxicoService = new BanxicoClientService(httpClient, _db, mockLogger.Object, mockConfig.Object);
        _service = new RevaluacionCambiariaService(_db, _banxicoService, _mockTenantProvider.Object);
    }

    public void Dispose()
    {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    [Fact]
    public async Task GenerarPoliza_NoDeberiaTenerDescuadresPorCentavos_CuandoHayFluctuacion()
    {
        // Arrange
        _db.CatCuentas.Add(new CatCuenta { Id = Guid.NewGuid(), CodigoCuenta = "701.01", Nombre = "Ganancia Cambiaria", Naturaleza = 'A', CodigoAgrupadorSat = "701.01", EntidadRfc = TenantRfc });
        _db.CatCuentas.Add(new CatCuenta { Id = Guid.NewGuid(), CodigoCuenta = "702.01", Nombre = "Pérdida Cambiaria", Naturaleza = 'D', CodigoAgrupadorSat = "702.01", EntidadRfc = TenantRfc });
        
        var ctaUsd = new CatCuenta { Id = Guid.NewGuid(), CodigoCuenta = "102.01", Nombre = "Banamex USD", MonedaId = "USD", Naturaleza = 'D', CodigoAgrupadorSat = "102.01", EntidadRfc = TenantRfc };
        var ctaMxn = new CatCuenta { Id = Guid.NewGuid(), CodigoCuenta = "102.01.01", Nombre = "Banamex USD (Complementaria MXN)", MonedaId = "MXN", Naturaleza = 'D', CuentaPadreId = ctaUsd.Id, CodigoAgrupadorSat = "102.01", EntidadRfc = TenantRfc };
        
        _db.CatCuentas.Add(ctaUsd);
        _db.CatCuentas.Add(ctaMxn);

        var poliza1 = new Poliza
        {
            EntidadRfc = TenantRfc, Ejercicio = 2026, Periodo = 1, Fecha = new DateOnly(2026, 1, 10), Concepto = "Compra divisa", Tipo = TipoPoliza.Ingresos
        };
        poliza1.Detalles.Add(new PolizaDetalle { CuentaId = ctaUsd.Id, Debe = 100m, Haber = 0 });
        poliza1.Detalles.Add(new PolizaDetalle { CuentaId = ctaMxn.Id, Debe = 1750.00m, Haber = 0 });
        _db.Polizas.Add(poliza1);
        
        await _db.SaveChangesAsync();

        // Act
        var poliza = await _service.GenerarPolizaRevaluacionAsync(2026, 1, Guid.NewGuid(), false);

        // Assert
        Assert.NotNull(poliza);
        Assert.Equal(2, poliza.Detalles.Count);
        
        var cargoComp = poliza.Detalles.FirstOrDefault(d => d.CuentaId == ctaMxn.Id);
        Assert.NotNull(cargoComp);
        Assert.Equal(250.00m, cargoComp!.Debe);
        Assert.Equal(0m, cargoComp.Haber);
        
        var sumDebe = poliza.Detalles.Sum(d => d.Debe);
        var sumHaber = poliza.Detalles.Sum(d => d.Haber);
        Assert.Equal(sumDebe, sumHaber);
    }
}
