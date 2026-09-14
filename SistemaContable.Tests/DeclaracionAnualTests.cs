using System;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Services;
using Xunit;

namespace SistemaContable.Tests;

public class DeclaracionAnualTests
{
    [Fact]
    public void ConciliacionFiscal_CalculaCorrectamente()
    {
        // Arrange
        var service = new ConciliacionContableFiscalService();

        decimal utilidadContable = 1000000m;
        decimal ajusteAcumulable = 50000m; 
        decimal anticiposClientes = 20000m; // Se sumará directo al probar el obj
        
        decimal depreciacionContable = 100000m;
        decimal noDeducibles = 30000m;
        
        decimal ajusteDeducible = 0m;
        decimal deduccionFiscalActivos = 120000m;
        
        // Act
        var res = service.GenerarConciliacion(
            utilidadContable,
            ajusteAcumulable,
            ajusteDeducible,
            depreciacionContable,
            deduccionFiscalActivos,
            noDeducibles
        );
        
        // Formula:
        // Sumas = 1,000,000 + 50,000 + 100,000 + 30,000 = 1,180,000
        // Restas = 120,000
        // Res = 1,060,000
        
        Assert.Equal(1060000m, res.ResultadoFiscal);
    }

    [Fact]
    public async System.Threading.Tasks.Task AjusteAnualInflacion_CalculaCorrectamenteFactor()
    {
        // Arrange
        // (INPC Dic Ejercicio / INPC Dic Anterior) - 1
        // (130 / 120) - 1 = 1.083333 - 1 = 0.0833
        var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<SistemaContable.Api.Data.AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var db = new SistemaContable.Api.Data.AppDbContext(options, null);
        var service = new AjusteAnualInflacionService(db);
        var res = await service.CalcularAjusteAnualAsync("RFC", 2026, 130m, 120m);

        Assert.Equal(0.0833m, res.FactorAjusteAnual);
    }

    [Fact]
    public void CufinCuca_ActualizaCorrectamente()
    {
        // Arrange
        var service = new CufinCucaService();
        
        // Act
        // factor = 130 / 120 = 1.0833
        // Cufin = (1,000,000 * 1.0833) + 200,000 - 50,000 = 1,083,300 + 150,000 = 1,233,300
        var res = service.CalcularActualizacionAnual(2026, 1000000m, 500000m, 130m, 120m, 200000m, 100000m, 50000m, 0);

        Assert.Equal(1.0833m, res.FactorActualizacion);
        Assert.Equal(1233300m, res.SaldoActualizadoCufin);
        // Cuca = (500,000 * 1.0833) + 100,000 - 0 = 541,650 + 100,000 = 641,650
        Assert.Equal(641650m, res.SaldoActualizadoCuca);
    }
}
