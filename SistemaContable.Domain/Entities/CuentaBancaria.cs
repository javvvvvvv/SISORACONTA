namespace SistemaContable.Domain.Entities;

/// <summary>
/// Representa una cuenta bancaria de la empresa.
/// Soporta múltiples monedas y tipos de cuenta.
/// </summary>
public class CuentaBancaria : BaseEntity
{
    public required string RFC { get; set; }
    public required string NumeroCuenta { get; set; }
    public required string NumeroClabe { get; set; }
    public required string NombreBanco { get; set; }
    public required string CodigoBanco { get; set; } // Code SAT (002 = BANAMEX, 006 = BANCOMEXT, etc.)
    public required string Moneda { get; set; } // MXN, USD, EUR, etc.
    public required string TipoCuenta { get; set; } // Checking, Savings, Credit
    public required string Titular { get; set; }
    
    public decimal SaldoInicial { get; set; }
    public decimal SaldoActual { get; set; }
    public DateTime? FechaUltimaOperacion { get; set; }
    public DateTime FechaApertura { get; set; }
    public DateTime? FechaCierre { get; set; }
    
    public bool Activa { get; set; } = true;
    public int DiaConciliacion { get; set; } = 15;
    
    // Multi-tenancy (inherited from BaseEntity but explicitly tracked)
    // EntidadRfc is the parent company (owner of this bank account)
    
    // RFC SAT fields para validación
    public string? NumeroInterior { get; set; }
    public string? NumeroExterior { get; set; }
    public string? Calle { get; set; }
    public string? Colonia { get; set; }
    public string? Municipio { get; set; }
    public string? Estado { get; set; }
    public string? CodigoPostal { get; set; }
    public string? Pais { get; set; }
    
    // Relaciones
    public virtual ICollection<MovimientoBancario> Movimientos { get; set; } = [];
    public virtual ICollection<ConciliacionBancaria> Conciliaciones { get; set; } = [];
}
