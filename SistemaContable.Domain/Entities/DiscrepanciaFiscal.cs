using System;

namespace SistemaContable.Domain.Entities;

public class DiscrepanciaFiscal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntidadRfc { get; set; } = null!;
    public int Ejercicio { get; set; }
    public int Mes { get; set; }
    
    // Categoría: CancelacionesNoReflejadas, ComprobantesHuerfanos, InconsistenciaMetodoPago, DiscrepanciaRetenciones
    public string Categoria { get; set; } = null!; 
    
    public Guid? UuidCfdi { get; set; }
    public string Detalles { get; set; } = null!; // JSON o texto
    public DateTimeOffset FechaDeteccion { get; set; } = DateTimeOffset.UtcNow;
    public string Estatus { get; set; } = "Abierta"; // Abierta, Atendida
}
