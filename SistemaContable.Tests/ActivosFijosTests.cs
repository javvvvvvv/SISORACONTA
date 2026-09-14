using System;
using System.Collections.Generic;
using SistemaContable.Api.Services;
using SistemaContable.Domain.Entities;
using Xunit;

namespace SistemaContable.Tests;

public class ActivosFijosTests
{
    [Fact]
    public void CalcularCierre_TruncaFactorActualizacionACuatroDecimales()
    {
        // Arrange
        var inpcMock = new InpcProviderService(); // 2025/6 = 130.50, 2026/6 = 135.20
        var svc = new DepreciacionService(inpcMock);

        var activos = new List<ActivoFijo>
        {
            new ActivoFijo
            {
                MontoOriginalInversion = 10000m,
                FechaAdquisicion = new DateTime(2025, 6, 15),
                VidaUtilMeses = 40, // 25% anual
                ValorResidual = 0m,
                TasaFiscalAnual = 0.25m
            }
        };

        // Act
        // Mitad periodo en 2026 será mes 6. INPC: 135.20. INPC Adquisición: 130.50
        // Factor = 135.20 / 130.50 = 1.03601532567...
        // Truncado a 4 dec: 1.0360
        var resultado = svc.CalcularCierre(activos, 2026, 12);

        // Assert
        Assert.Single(resultado);
        var r = resultado[0];
        
        // 10000 / 40 = 250
        Assert.Equal(250m, r.DepreciacionContableMensual);
        
        // 135.20 / 130.50 -> 1.0360
        Assert.Equal(1.0360m, r.FactorActualizacion);
        
        // 10000 * 0.25 * 1.0360 = 2590
        Assert.Equal(2590m, r.DeduccionFiscalAnual);
    }
}
