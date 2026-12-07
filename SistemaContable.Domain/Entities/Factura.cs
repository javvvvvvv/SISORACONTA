namespace SistemaContable.Domain.Entities;

/// <summary>
/// Factura CFDI (Compras o Ventas)
/// Vincula Orden → Factura → Póliza en un flujo integrado
/// </summary>
public class Factura : BaseEntity
{
    // Identificación
    public required string Folio { get; set; }
    public required string Serie { get; set; }
    public string NumeroCompleto => $"{Serie}-{Folio}";
    
    public DateTime FechaEmision { get; set; }
    public DateTime FechaTimbrado { get; set; }
    public DateTime FechaVencimiento { get; set; }
    
    // Tipo
    public required string Tipo { get; set; } // Compra, Venta
    public required Guid? ProveedorId { get; set; }
    public required Guid? ClienteId { get; set; }
    
    // Referencias
    public Guid? OrdenCompraId { get; set; }
    public Guid? OrdenVentaId { get; set; }
    public Guid? PolizaId { get; set; }
    
    // CFDI
    public required string UuidCfdi { get; set; }
    public string? NoCertificadoCfdi { get; set; }
    public DateTime? FechaCancelacion { get; set; }
    public string? MotivoCancel { get; set; }
    
    // Datos fiscales
    public string LugarExpedicion { get; set; } = string.Empty;
    public string RegimenFiscal { get; set; } = string.Empty;
    
    // Términos
    public int DiasCredito { get; set; } = 0;
    public string FormaPago { get; set; } = string.Empty;
    public string Moneda { get; set; } = "MXN";
    public decimal TipoCambio { get; set; } = 1;
    
    // Importes
    public decimal Subtotal { get; set; }
    public decimal DescuentoAutorizado { get; set; } = 0;
    public decimal BaseImponible { get; set; }
    public decimal IVA { get; set; }
    public decimal IEPS { get; set; }
    public decimal Retenciones { get; set; } = 0;
    public decimal OtrosImpuestos { get; set; } = 0;
    public decimal Total { get; set; }
    
    // Control de pago/cobranza
    public decimal Pagado { get; set; } = 0;
    public decimal Pendiente => Total - Pagado;
    public int DiasMora => (int)(DateTime.Now - FechaVencimiento).TotalDays;
    
    // Estado
    public string Estado { get; set; } = "Registrada"; // Registrada, Timbrada, Pagada, Cancelada, Vencida
    public string? Observaciones { get; set; }
    
    // Auditoría
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    
    // Relaciones
    public virtual Proveedor? Proveedor { get; set; }
    public virtual Cliente? Cliente { get; set; }
    public virtual OrdenCompra? OrdenCompra { get; set; }
    public virtual OrdenVenta? OrdenVenta { get; set; }
    public virtual Poliza? Poliza { get; set; }
    public virtual ICollection<FacturaDetalle> Detalles { get; set; } = [];
    public virtual ICollection<PagoFactura> Pagos { get; set; } = [];
}

/// <summary>
/// Detalle de líneas en la Factura
/// </summary>
public class FacturaDetalle : BaseEntity
{
    public required Guid FacturaId { get; set; }
    
    public int NumeroLinea { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string ClaveProdServ { get; set; } = string.Empty; // SAT
    public string ClaveUnidad { get; set; } = "H87"; // SAT (Pieza)
    
    public decimal Cantidad { get; set; }
    public string Unidad { get; set; } = "Pieza";
    public decimal PrecioUnitario { get; set; }
    public decimal Importe { get; set; }
    
    public decimal PorcentajeDescuento { get; set; } = 0;
    public decimal Descuento { get; set; } = 0;
    public decimal ImporteNeto { get; set; }
    
    // Impuestos de línea
    public decimal PorcentajeIVA { get; set; } = 16;
    public decimal IVA { get; set; }
    public decimal PorcentajeIEPS { get; set; } = 0;
    public decimal IEPS { get; set; } = 0;
    
    // Relaciones
    public virtual Factura? Factura { get; set; }
}

/// <summary>
/// Registro de pagos/cobranzas contra facturas
/// </summary>
public class PagoFactura : BaseEntity
{
    public required Guid FacturaId { get; set; }
    public required Guid? PolizaId { get; set; }
    
    public DateTime FechaPago { get; set; }
    public decimal Monto { get; set; }
    public string Referencia { get; set; } = string.Empty; // Número de cheque, transferencia, etc.
    
    public string Tipo { get; set; } = "Parcial"; // Total, Parcial
    public string FormaPago { get; set; } = string.Empty; // Transferencia, Cheque, Efectivo
    
    // Observaciones
    public string? Observaciones { get; set; }
    
    // Auditoría
    public DateTime FechaCreacion { get; set; }
    
    // Relaciones
    public virtual Factura? Factura { get; set; }
    public virtual Poliza? Poliza { get; set; }
}
