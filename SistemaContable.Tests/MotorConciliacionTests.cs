using System;
using SistemaContable.Application.Reconciliation;
using Xunit;

namespace SistemaContable.Tests;

public class MotorConciliacionTests
{
    private readonly MotorConciliacionService _motor = new();

    [Fact]
    public void EvaluarCoincidencia_Exacta_RetornaScore100()
    {
        // Arrange
        var banco = new MovimientoBancario(Guid.NewGuid(), new DateOnly(2026, 9, 13), "PAGO PROVEEDOR A", "SPEI12345", 1500m);
        var libro = new PartidaContableBancos(Guid.NewGuid(), new DateOnly(2026, 9, 13), 1500m, "SPEI12345", "PAGO PROVEEDOR A", Guid.NewGuid());
        
        // Act
        var result = _motor.EvaluarCoincidencia(banco, libro, 1500m);

        // Assert
        Assert.True(result.EsAutoMatch);
        Assert.Equal(100, result.TotalPuntos);
    }

    [Fact]
    public void EvaluarCoincidencia_SinCoincidenciaDeMonto_RetornaCero()
    {
        // Arrange
        var banco = new MovimientoBancario(Guid.NewGuid(), new DateOnly(2026, 9, 13), "PAGO PROVEEDOR A", "SPEI12345", 1500m);
        var libro = new PartidaContableBancos(Guid.NewGuid(), new DateOnly(2026, 9, 13), 1500.01m, "SPEI12345", "PAGO PROVEEDOR A", Guid.NewGuid());
        
        // Act
        var result = _motor.EvaluarCoincidencia(banco, libro);

        // Assert
        Assert.False(result.EsAutoMatch);
        Assert.Equal(0, result.TotalPuntos);
    }

    [Fact]
    public void EvaluarCoincidencia_SimilitudSinCFDI_RetornaMenosDe95()
    {
        // Arrange
        var banco = new MovimientoBancario(Guid.NewGuid(), new DateOnly(2026, 9, 13), "PAGO PROVEEDOR", "SPEI123", 1500m);
        var libro = new PartidaContableBancos(Guid.NewGuid(), new DateOnly(2026, 9, 15), 1500m, "DIFERENTE", "PAGO PROVEEDORES", null);
        
        // Act
        // Monto idéntico: 50 pts
        // Fecha difiere por 2 días: 15 pts
        // Levenshtein PAGO PROVEEDOR vs PAGO PROVEEDORES es > 0.80: 10 pts
        // Total: 75 pts
        var result = _motor.EvaluarCoincidencia(banco, libro, null);

        // Assert
        Assert.False(result.EsAutoMatch);
        Assert.Equal(75, result.TotalPuntos);
    }
}
