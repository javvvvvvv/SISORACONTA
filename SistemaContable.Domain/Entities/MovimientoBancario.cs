namespace SistemaContable.Domain.Entities;

/// <summary>
/// Representa un movimiento bancario (depósito, retiro, transferencia, etc.)
/// Vinculado a una póliza contable.
/// </summary>
public class MovimientoBancario : BaseEntity
{
    public required Guid CuentaBancariaId { get; set; }
    public required Guid? PolizaId { get; set; }
    public required string Tipo { get; set; } // Deposito, Retiro, Transferencia, Cheque, etc.
    public required string Referencia { get; set; } // Número de cheque, referencia bancaria, etc.
    public required string Descripcion { get; set; }
    
    public DateTime FechaMovimiento { get; set; }
    public DateTime FechaValor { get; set; }
    public required string Moneda { get; set; }
    
    public decimal Monto { get; set; }
    public decimal Comisiones { get; set; } = 0;
    public decimal ImpuestosRetenidos { get; set; } = 0;
    
    // Saldo antes y después
    public decimal SaldoAnterior { get; set; }
    public decimal SaldoActual { get; set; }
    
    // Información del tercero
    public string? NombreTercero { get; set; }
    public string? RfcTercero { get; set; }
    public string? CuentaTercero { get; set; }
    public string? ClabeTercero { get; set; }
    
    // Conciliación
    public bool Conciliado { get; set; } = false;
    public DateTime? FechaConciliacion { get; set; }
    public string? ObservacionesConciliacion { get; set; }
    
    // Auditoría
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    
    // Relaciones
    public virtual CuentaBancaria? CuentaBancaria { get; set; }
    public virtual Poliza? Poliza { get; set; }
}
