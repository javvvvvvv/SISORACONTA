using System;

namespace SistemaContable.Domain.Entities;

public class Cfdi
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntidadRfc { get; set; } = null!;
    public Guid Uuid { get; set; }
    public string EmisorRfc { get; set; } = null!;
    public string ReceptorRfc { get; set; } = null!;
    public decimal Total { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Iva { get; set; }
    public decimal RetencionesIsr { get; set; }
    public decimal RetencionesIva { get; set; }
    public string MetodoPago { get; set; } = null!; // PUE / PPD
    public string FormaPago { get; set; } = null!;
    public string TipoComprobante { get; set; } = null!; // I, E, P, N
    public string EstatusSat { get; set; } = "Vigente"; // Vigente, Cancelado
    public DateTime FechaEmision { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
