using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Api.Services;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;
using Xunit;

namespace SistemaContable.Tests;

public class InventariosTests
{
    [Fact]
    public async Task PEPS_AgotaCapasAntiguasPrimero()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var db = new AppDbContext(options, null);
        var service = new KardexValuacionService(db);

        var articuloId = Guid.NewGuid();
        var articulo = new Articulo
        {
            Id = articuloId,
            EntidadRfc = "AAA010101AAA",
            Sku = "TEST-PEPS",
            Descripcion = "Test",
            MetodoValuacion = MetodoValuacion.PEPS
        };
        db.Articulos.Add(articulo);

        // Capa 1: 10 unidades a $10 c/u
        db.CapasPeps.Add(new CapaPeps
        {
            Id = Guid.NewGuid(),
            ArticuloId = articuloId,
            FechaEntrada = DateTimeOffset.UtcNow.AddDays(-10),
            CantidadOriginal = 10,
            CantidadRemanente = 10,
            CostoUnitario = 10m
        });

        // Capa 2: 5 unidades a $12 c/u
        db.CapasPeps.Add(new CapaPeps
        {
            Id = Guid.NewGuid(),
            ArticuloId = articuloId,
            FechaEntrada = DateTimeOffset.UtcNow.AddDays(-5),
            CantidadOriginal = 5,
            CantidadRemanente = 5,
            CostoUnitario = 12m
        });

        // Movimiento inicial simulando existencia para pasar la validación
        db.MovimientosKardex.Add(new MovimientoKardex
        {
            Id = Guid.NewGuid(),
            ArticuloId = articuloId,
            ExistenciaFisica = 15,
            SaldoMonetario = (10 * 10m) + (5 * 12m),
            Fecha = DateTimeOffset.UtcNow.AddDays(-1)
        });

        await db.SaveChangesAsync();

        // Act 1: Vender 8 unidades. Deberían salir de la Capa 1 (10 a $10). Costo = 8 * 10 = $80.
        var poliza1 = await service.RegistrarSalidaVentaAsync(articuloId, 8, "FAC-1", Guid.NewGuid(), "AAA010101AAA", 2026, 9);
        var mov1 = await db.MovimientosKardex.OrderByDescending(m => m.Fecha).FirstAsync();

        // Act 2: Vender 4 unidades. Deberían salir 2 de la Capa 1 ($10) y 2 de la Capa 2 ($12). Costo = 20 + 24 = $44.
        var poliza2 = await service.RegistrarSalidaVentaAsync(articuloId, 4, "FAC-2", Guid.NewGuid(), "AAA010101AAA", 2026, 9);
        var mov2 = await db.MovimientosKardex.OrderByDescending(m => m.Fecha).FirstAsync();

        // Assert
        Assert.Equal(80m, mov1.CostoTotal);
        Assert.Equal(10m, mov1.CostoUnitario);

        Assert.Equal(44m, mov2.CostoTotal);
        Assert.Equal(11m, mov2.CostoUnitario); // $44 / 4 = $11 promedio de esa venta

        // Verificar remanentes
        var capas = await db.CapasPeps.Where(c => c.ArticuloId == articuloId).OrderBy(c => c.FechaEntrada).ToListAsync();
        Assert.Equal(0m, capas[0].CantidadRemanente);
        Assert.Equal(3m, capas[1].CantidadRemanente); // Quedaban 5, se usaron 2
    }
}
