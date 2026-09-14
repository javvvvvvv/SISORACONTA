using System;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;
using Xunit;

namespace SistemaContable.Tests;

public class PolizaTests
{
    [Fact]
    public void AsentarEnFirme_PolizaDescuadrada_LanzaExcepcion()
    {
        // Arrange
        var poliza = new Poliza
        {
            EntidadRfc = "XAXX010101000",
            Ejercicio = 2026,
            Periodo = 9,
            Tipo = TipoPoliza.Diario,
            Folio = 1,
            Fecha = new DateOnly(2026, 9, 13),
            Concepto = "Poliza Descuadrada de Prueba"
        };

        var cuenta1 = new CatCuenta
        {
            CodigoCuenta = "100-000",
            Nombre = "Caja",
            CodigoAgrupadorSat = "101.01",
            PermiteMovimientos = true,
            Naturaleza = 'D'
        };

        poliza.Detalles.Add(new PolizaDetalle
        {
            Cuenta = cuenta1,
            Debe = 1000m,
            Haber = 0m,
            NumeroPartida = 1
        });

        poliza.Detalles.Add(new PolizaDetalle
        {
            Cuenta = cuenta1,
            Debe = 0m,
            Haber = 900m, // Descuadre de 100
            NumeroPartida = 2
        });

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => poliza.AsentarEnFirme());
        Assert.Contains("está descuadrada", ex.Message);
    }

    [Fact]
    public void AsentarEnFirme_PolizaCuadrada_CambiaEstadoAPosted()
    {
        // Arrange
        var poliza = new Poliza
        {
            EntidadRfc = "XAXX010101000",
            Ejercicio = 2026,
            Periodo = 9,
            Tipo = TipoPoliza.Diario,
            Folio = 2,
            Fecha = new DateOnly(2026, 9, 13),
            Concepto = "Poliza Cuadrada de Prueba"
        };

        var cuenta1 = new CatCuenta
        {
            CodigoCuenta = "100-000",
            Nombre = "Caja",
            CodigoAgrupadorSat = "101.01",
            PermiteMovimientos = true,
            Naturaleza = 'D'
        };

        poliza.Detalles.Add(new PolizaDetalle
        {
            Cuenta = cuenta1,
            Debe = 1000m,
            Haber = 0m,
            NumeroPartida = 1
        });

        poliza.Detalles.Add(new PolizaDetalle
        {
            Cuenta = cuenta1,
            Debe = 0m,
            Haber = 1000m, 
            NumeroPartida = 2
        });

        // Act
        poliza.AsentarEnFirme();

        // Assert
        Assert.Equal(EstadoPoliza.Posted, poliza.Estado);
    }
}
