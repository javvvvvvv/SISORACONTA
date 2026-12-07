namespace SistemaContable.Domain.Entities;

/// <summary>
/// Representa la conciliación bancaria (comparación entre sistema y banco)
/// Implementa el proceso de 3 vías (Sistema, Banco, Diferencias)
/// </summary>
public class ConciliacionBancaria : BaseEntity
{
    public required Guid CuentaBancariaId { get; set; }
    
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public DateTime FechaConciliacion { get; set; }
    
    // Saldos
    public decimal SaldoSistema { get; set; }
    public decimal SaldoBanco { get; set; }
    public decimal Diferencia => Math.Abs(SaldoSistema - SaldoBanco);
    
    // Movimientos en tránsito
    public int DepositosEnTransito { get; set; }
    public decimal MontoDepositosEnTransito { get; set; }
    
    public int ChequesEmitidosNoCompensados { get; set; }
    public decimal MontoChequesNoCompensados { get; set; }
    
    // Diferencias identificadas
    public int DiferenciasIdentificadas { get; set; }
    public decimal MontoDiferenciasIdentificadas { get; set; }
    
    // Estado
    public string Estado { get; set; } = "Pendiente"; // Pendiente, Conciliado, Diferencias, Revisión
    public bool Conciliada { get; set; } = false;
    
    // Notas
    public string? Observaciones { get; set; }
    
    // Usuario que concilió
    public string? UsuarioConciliacion { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    
    // Relaciones
    public virtual CuentaBancaria? CuentaBancaria { get; set; }
    public virtual ICollection<DividendoConciliacion> Dividendos { get; set; } = [];
}

/// <summary>
/// Detalle de diferencias encontradas en la conciliación
/// </summary>
public class DividendoConciliacion : BaseEntity
{
    public required Guid ConciliacionBancariaId { get; set; }
    public required Guid MovimientoBancarioId { get; set; }
    
    public string Tipo { get; set; } = string.Empty; // SoloEnSistema, SoloEnBanco, DiferenciaImporte, DiferenciaFecha
    public string Descripcion { get; set; } = string.Empty;
    
    public decimal Monto { get; set; }
    public string Estado { get; set; } = "Identificado"; // Identificado, Resuelta, Pendiente
    
    public string? Resolucion { get; set; }
    public DateTime? FechaResolucion { get; set; }
    
    // Relaciones
    public virtual ConciliacionBancaria? ConciliacionBancaria { get; set; }
    public virtual MovimientoBancario? MovimientoBancario { get; set; }
}
