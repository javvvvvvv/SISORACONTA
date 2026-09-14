using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;
using SistemaContable.Api.Data;

namespace SistemaContable.Api.Services;

public class KardexValuacionService
{
    private readonly AppDbContext _db;

    public KardexValuacionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Poliza> RegistrarSalidaVentaAsync(Guid articuloId, decimal cantidad, string folioFactura, Guid uuidCfdi, string tenantRfc, int ejercicio, int mes)
    {
        var articulo = await _db.Articulos.FindAsync(articuloId);
        if (articulo == null) throw new Exception("Artículo no encontrado");

        var kardexAnterior = await _db.MovimientosKardex
            .Where(m => m.ArticuloId == articuloId)
            .OrderByDescending(m => m.Fecha)
            .ThenByDescending(m => m.Id)
            .FirstOrDefaultAsync();

        decimal existenciaActual = kardexAnterior?.ExistenciaFisica ?? 0;
        if (existenciaActual < cantidad)
            throw new Exception($"Existencia insuficiente. Disponible: {existenciaActual}");

        decimal costoCalculado = 0;

        if (articulo.MetodoValuacion == MetodoValuacion.PEPS)
        {
            costoCalculado = await ConsumirCapasPepsAsync(articuloId, cantidad);
        }
        else // Costo Promedio
        {
            var saldoActual = kardexAnterior?.SaldoMonetario ?? 0;
            var costoPromedio = existenciaActual == 0 ? 0 : saldoActual / existenciaActual;
            costoCalculado = costoPromedio * cantidad;
        }

        var mov = new MovimientoKardex
        {
            Id = Guid.NewGuid(),
            ArticuloId = articuloId,
            Fecha = DateTimeOffset.UtcNow,
            TipoMovimiento = TipoMovimientoKardex.SalidaVenta,
            Cantidad = cantidad,
            CostoTotal = Math.Round(costoCalculado, 2),
            CostoUnitario = Math.Round(costoCalculado / cantidad, 2),
            ExistenciaFisica = existenciaActual - cantidad,
            SaldoMonetario = (kardexAnterior?.SaldoMonetario ?? 0) - Math.Round(costoCalculado, 2),
            FolioDocumento = folioFactura,
            UuidCfdi = uuidCfdi
        };

        _db.MovimientosKardex.Add(mov);

        var poliza = new Poliza
        {
            Id = Guid.NewGuid(),
            EntidadRfc = tenantRfc,
            Ejercicio = ejercicio,
            Periodo = mes,
            Tipo = TipoPoliza.Diario,
            Fecha = new DateOnly(ejercicio, mes, DateTime.UtcNow.Day),
            Concepto = $"Costo de Venta S/F {folioFactura} - SKU {articulo.Sku}"
        };

        poliza.Detalles.Add(new PolizaDetalle
        {
            Id = Guid.NewGuid(),
            CuentaId = articulo.CuentaCostoVentaId,
            ConceptoPartida = $"Costo de Ventas - SKU {articulo.Sku}",
            Debe = mov.CostoTotal,
            Haber = 0
        });

        poliza.Detalles.Add(new PolizaDetalle
        {
            Id = Guid.NewGuid(),
            CuentaId = articulo.CuentaInventarioId,
            ConceptoPartida = $"Salida Inventario - SKU {articulo.Sku}",
            Debe = 0,
            Haber = mov.CostoTotal
        });

        _db.Polizas.Add(poliza);
        await _db.SaveChangesAsync();

        return poliza;
    }

    public async Task<decimal> ConsumirCapasPepsAsync(Guid articuloId, decimal cantidadPorConsumir)
    {
        var capasDisponibles = await _db.CapasPeps
            .Where(c => c.ArticuloId == articuloId && c.CantidadRemanente > 0)
            .OrderBy(c => c.FechaEntrada)
            .ThenBy(c => c.Id)
            .ToListAsync();

        decimal costoTotal = 0;
        decimal cantidadRestante = cantidadPorConsumir;

        foreach (var capa in capasDisponibles)
        {
            if (cantidadRestante <= 0) break;

            if (capa.CantidadRemanente >= cantidadRestante)
            {
                costoTotal += cantidadRestante * capa.CostoUnitario;
                capa.CantidadRemanente -= cantidadRestante;
                cantidadRestante = 0;
            }
            else
            {
                costoTotal += capa.CantidadRemanente * capa.CostoUnitario;
                cantidadRestante -= capa.CantidadRemanente;
                capa.CantidadRemanente = 0;
            }
        }

        if (cantidadRestante > 0)
        {
            throw new Exception($"Las capas PEPS son insuficientes para surtir la cantidad requerida. Faltan {cantidadRestante} unidades.");
        }

        return costoTotal;
    }
}
