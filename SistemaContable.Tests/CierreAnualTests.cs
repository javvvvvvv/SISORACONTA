using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Moq;
using SistemaContable.Api.Data;
using SistemaContable.Api.Services;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;
using Xunit;

namespace SistemaContable.Tests;

public class CierreAnualTests
{
    [Fact]
    public async Task EjecutarCierre_DejaSaldosResultadosEnCero()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var tenantProviderMock = new Mock<ITenantProvider>();
        tenantProviderMock.Setup(m => m.TenantId).Returns("RFC-TEST");

        using (var db = new AppDbContext(options, new SistemaContable.Infrastructure.Interceptors.InmutabilidadPolizaInterceptor(), tenantProviderMock.Object))
        {
            // Seed Cuentas
            var cuentaVentas = new CatCuenta { Id = Guid.NewGuid(), CodigoCuenta = "401.01", Nombre = "Ventas", CodigoAgrupadorSat = "401" };
            var cuentaCostos = new CatCuenta { Id = Guid.NewGuid(), CodigoCuenta = "501.01", Nombre = "Costos", CodigoAgrupadorSat = "501" };
            var cuentaPyG = new CatCuenta { Id = Guid.NewGuid(), CodigoCuenta = "305.01", Nombre = "Pérdidas y Ganancias", CodigoAgrupadorSat = "305" };
            
            db.CatCuentas.AddRange(cuentaVentas, cuentaCostos, cuentaPyG);

            // Seed Polizas en periodo 12
            var poliza1 = new Poliza
            {
                Id = Guid.NewGuid(),
                EntidadRfc = "RFC-TEST",
                Ejercicio = 2026,
                Periodo = 12,
                Concepto = "Poliza test",
                Estado = EstadoPoliza.Posted,
                Detalles = new List<PolizaDetalle>
                {
                    new PolizaDetalle { CuentaId = cuentaVentas.Id, Debe = 0, Haber = 10000m },
                    new PolizaDetalle { CuentaId = cuentaCostos.Id, Debe = 4000m, Haber = 0 }
                }
            };
            db.Polizas.Add(poliza1);
            await db.SaveChangesAsync();
        }

        using (var db = new AppDbContext(options, new SistemaContable.Infrastructure.Interceptors.InmutabilidadPolizaInterceptor(), tenantProviderMock.Object))
        {
            var mockBackup = new Mock<TenantBackupService>(db);
            var sut = new CierreEjercicioService(db, tenantProviderMock.Object, mockBackup.Object);

            // Act
            await sut.EjecutarCierreAsync(2026, Guid.NewGuid());
        }

        // Assert
        using (var db = new AppDbContext(options, new SistemaContable.Infrastructure.Interceptors.InmutabilidadPolizaInterceptor(), tenantProviderMock.Object))
        {
            // La cuenta 401.01 (Ventas) tenía Haber 10,000. 
            // En el cierre (mes 13) debió cargarse (Debe) con 10,000.
            var cuentaVentas = await db.CatCuentas.FirstAsync(c => c.CodigoCuenta == "401.01");
            var movimientosVentas = await db.PolizaDetalles
                .Include(d => d.Poliza)
                .Where(d => d.CuentaId == cuentaVentas.Id && d.Poliza.Ejercicio == 2026)
                .ToListAsync();

            var sumVentasDebe = movimientosVentas.Sum(m => m.Debe);
            var sumVentasHaber = movimientosVentas.Sum(m => m.Haber);
            
            Assert.Equal(sumVentasDebe, sumVentasHaber); // Saldo final cero

            var cuentaCostos = await db.CatCuentas.FirstAsync(c => c.CodigoCuenta == "501.01");
            var movimientosCostos = await db.PolizaDetalles
                .Include(d => d.Poliza)
                .Where(d => d.CuentaId == cuentaCostos.Id && d.Poliza.Ejercicio == 2026)
                .ToListAsync();

            var sumCostosDebe = movimientosCostos.Sum(m => m.Debe);
            var sumCostosHaber = movimientosCostos.Sum(m => m.Haber);
            
            Assert.Equal(sumCostosDebe, sumCostosHaber); // Saldo final cero

            // Validar que la cuenta PyG tiene los 6,000 de utilidad
            var cuentaPyG = await db.CatCuentas.FirstAsync(c => c.CodigoCuenta == "305.01");
            var movimientosPyG = await db.PolizaDetalles
                .Include(d => d.Poliza)
                .Where(d => d.CuentaId == cuentaPyG.Id && d.Poliza.Ejercicio == 2026)
                .ToListAsync();

            Assert.Equal(0, movimientosPyG.Sum(m => m.Debe));
            Assert.Equal(6000m, movimientosPyG.Sum(m => m.Haber)); // 10000 ventas - 4000 costos
        }
    }
}
