using System;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Domain.Entities;

public class Articulo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string EntidadRfc { get; set; }
    public required string Sku { get; set; }
    public required string Descripcion { get; set; }
    public string UnidadMedidaSat { get; set; } = "H87"; // Pieza
    public MetodoValuacion MetodoValuacion { get; set; } = MetodoValuacion.CostoPromedio;
    public Guid CuentaInventarioId { get; set; }
    public Guid CuentaCostoVentaId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class MovimientoKardex
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ArticuloId { get; set; }
    public DateTimeOffset Fecha { get; set; } = DateTimeOffset.UtcNow;
    public TipoMovimientoKardex TipoMovimiento { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal CostoTotal { get; set; }
    
    public decimal ExistenciaFisica { get; set; }
    public decimal SaldoMonetario { get; set; }
    
    public string? FolioDocumento { get; set; }
    public Guid? UuidCfdi { get; set; }
}

public class CapaPeps
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ArticuloId { get; set; }
    public DateTimeOffset FechaEntrada { get; set; } = DateTimeOffset.UtcNow;
    public decimal CostoUnitario { get; set; }
    public decimal CantidadOriginal { get; set; }
    public decimal CantidadRemanente { get; set; }
}
