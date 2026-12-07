namespace SistemaContable.Domain.Entities;

/// <summary>
/// Orden de Compra (OC) - Flujo: OC → Factura → Póliza
/// </summary>
public class OrdenCompra : BaseEntity
{
    public required string Folio { get; set; }
    public DateTime FechaEmision { get; set; }
    public DateTime FechaEntregaEsperada { get; set; }
    public DateTime? FechaEntregaReal { get; set; }
    
    public required Guid ProveedorId { get; set; }
    public required Guid CuentaGastoId { get; set; }
    
    // Términos
    public int DiasCredito { get; set; } = 0;
    public string FormaPago { get; set; } = "Transferencia"; // Transferencia, Cheque, Efectivo
    public string Moneda { get; set; } = "MXN";
    public decimal TipoCambio { get; set; } = 1;
    
    // Importes
    public decimal Subtotal { get; set; }
    public decimal DescuentoAutorizado { get; set; } = 0;
    public decimal BaseImponible { get; set; }
    public decimal IVA { get; set; }
    public decimal IEPS { get; set; }
    public decimal OtrosImpuestos { get; set; }
    public decimal Total { get; set; }
    
    // Control
    public decimal Recibido { get; set; } = 0;
    public decimal Facturado { get; set; } = 0;
    public decimal Pagado { get; set; } = 0;
    
    // Estado
    public string Estado { get; set; } = "Creada"; // Creada, Confirmada, Recibida, Facturada, Pagada, Cancelada
    public string? Observaciones { get; set; }
    
    // Auditoría
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    public DateTime? FechaCancelacion { get; set; }
    
    // Relaciones
    public virtual Proveedor? Proveedor { get; set; }
    public virtual CatCuenta? CuentaGasto { get; set; }
    public virtual ICollection<OrdenCompraDetalle> Detalles { get; set; } = [];
    public virtual ICollection<Factura> Facturas { get; set; } = [];
}

/// <summary>
/// Detalle de líneas en la Orden de Compra
/// </summary>
public class OrdenCompraDetalle : BaseEntity
{
    public required Guid OrdenCompraId { get; set; }
    
    public int NumeroLinea { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string CodigoProducto { get; set; } = string.Empty;
    
    public decimal Cantidad { get; set; }
    public string Unidad { get; set; } = "Pieza"; // Pieza, Kg, Lt, etc.
    public decimal PrecioUnitario { get; set; }
    public decimal Importe { get; set; }
    
    public decimal PorcentajeDescuento { get; set; } = 0;
    public decimal Descuento { get; set; } = 0;
    public decimal ImporteNeto { get; set; }
    
    public decimal CantidadRecibida { get; set; } = 0;
    
    // Relaciones
    public virtual OrdenCompra? OrdenCompra { get; set; }
}

/// <summary>
/// Orden de Venta (OV) - Flujo: OV → Factura → Póliza
/// </summary>
public class OrdenVenta : BaseEntity
{
    public required string Folio { get; set; }
    public DateTime FechaEmision { get; set; }
    public DateTime FechaEntregaEsperada { get; set; }
    public DateTime? FechaEntregaReal { get; set; }
    
    public required Guid ClienteId { get; set; }
    public required Guid CuentaIngresoId { get; set; }
    
    // Términos
    public int DiasCredito { get; set; } = 0;
    public string FormaPago { get; set; } = "Transferencia";
    public string Moneda { get; set; } = "MXN";
    public decimal TipoCambio { get; set; } = 1;
    
    // Importes
    public decimal Subtotal { get; set; }
    public decimal DescuentoAutorizado { get; set; } = 0;
    public decimal BaseImponible { get; set; }
    public decimal IVA { get; set; }
    public decimal OtrosImpuestos { get; set; }
    public decimal Total { get; set; }
    
    // Control
    public decimal Despachado { get; set; } = 0;
    public decimal Facturado { get; set; } = 0;
    public decimal Cobrado { get; set; } = 0;
    
    // Estado
    public string Estado { get; set; } = "Creada"; // Creada, Confirmada, Parcial, Completa, Facturada, Cobrada, Cancelada
    public string? Observaciones { get; set; }
    
    // Auditoría
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    public DateTime? FechaCancelacion { get; set; }
    
    // Relaciones
    public virtual Cliente? Cliente { get; set; }
    public virtual CatCuenta? CuentaIngreso { get; set; }
    public virtual ICollection<OrdenVentaDetalle> Detalles { get; set; } = [];
    public virtual ICollection<Factura> Facturas { get; set; } = [];
}

/// <summary>
/// Detalle de líneas en la Orden de Venta
/// </summary>
public class OrdenVentaDetalle : BaseEntity
{
    public required Guid OrdenVentaId { get; set; }
    
    public int NumeroLinea { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string CodigoProducto { get; set; } = string.Empty;
    
    public decimal Cantidad { get; set; }
    public string Unidad { get; set; } = "Pieza";
    public decimal PrecioUnitario { get; set; }
    public decimal Importe { get; set; }
    
    public decimal PorcentajeDescuento { get; set; } = 0;
    public decimal Descuento { get; set; } = 0;
    public decimal ImporteNeto { get; set; }
    
    public decimal CantidadDespachada { get; set; } = 0;
    
    // Relaciones
    public virtual OrdenVenta? OrdenVenta { get; set; }
}
