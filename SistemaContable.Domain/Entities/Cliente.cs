namespace SistemaContable.Domain.Entities;

/// <summary>
/// Representa un cliente del negocio
/// Integrado con cobranza y aging de cuentas
/// </summary>
public class Cliente : BaseEntity
{
    public required string RFC { get; set; }
    public required string RazonSocial { get; set; }
    public string? NombreComercial { get; set; }
    
    // Tipo de cliente
    public string TipoCliente { get; set; } = "Empresa"; // Empresa, Persona Física, Extranjero
    public string RegimenFiscal { get; set; } = string.Empty;
    
    // Contacto
    public required string Correo { get; set; }
    public required string Telefono { get; set; }
    public string? Sitio { get; set; }
    
    // Domicilio Fiscal
    public required string Calle { get; set; }
    public required string NumeroExterior { get; set; }
    public string? NumeroInterior { get; set; }
    public required string Colonia { get; set; }
    public required string Municipio { get; set; }
    public required string Estado { get; set; }
    public required string CodigoPostal { get; set; }
    public required string Pais { get; set; }
    
    // Datos bancarios para depósitos
    public string? NombreBanco { get; set; }
    public string? NumeroCuenta { get; set; }
    public string? NumeroClabe { get; set; }
    public string? Moneda { get; set; }
    
    // Condiciones de venta
    public int DiasCredito { get; set; } = 0;
    public decimal LimiteCredito { get; set; } = 0;
    public string TerminoPago { get; set; } = "Neto"; // Neto, Contado, etc.
    
    // Información de cobranza
    public decimal SaldoActual { get; set; } = 0;
    public decimal SaldoVencido { get; set; } = 0;
    public decimal SaldoVencer { get; set; } = 0;
    
    // Persona de contacto
    public string? PersonaContacto { get; set; }
    public string? PuestoContacto { get; set; }
    
    // Estado
    public bool Activo { get; set; } = true;
    public DateTime FechaAlta { get; set; }
    public DateTime? FechaBaja { get; set; }
    
    // Auditoría
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    
    // Relaciones
    public virtual ICollection<Factura> Facturas { get; set; } = [];
    public virtual ICollection<OrdenVenta> OrdenesVenta { get; set; } = [];
    public virtual ICollection<AuxiliarCliente> Auxiliares { get; set; } = [];
    public virtual ICollection<AgingCliente> Agings { get; set; } = [];
}

/// <summary>
/// Auxiliar de clientes (CXC - Cuentas por Cobrar)
/// </summary>
public class AuxiliarCliente : BaseEntity
{
    public required Guid ClienteId { get; set; }
    public required Guid PolizaId { get; set; }
    
    public DateTime FechaOperacion { get; set; }
    public string Concepto { get; set; } = string.Empty;
    
    public decimal TotalOperacion { get; set; }
    public decimal BaseImponible { get; set; }
    public decimal IVA { get; set; }
    
    public string TipoOperacion { get; set; } = "Venta"; // Venta, Devolución, Ajuste
    
    // Relaciones
    public virtual Cliente? Cliente { get; set; }
    public virtual Poliza? Poliza { get; set; }
}

/// <summary>
/// Reporte de antigüedad de saldos (Aging) por cliente
/// </summary>
public class AgingCliente : BaseEntity
{
    public required Guid ClienteId { get; set; }
    
    public DateTime FechaGeneracion { get; set; }
    
    // Saldos por rangos
    public decimal SaldoVencido30 { get; set; } = 0; // Vencido > 30 días
    public decimal SaldoVencido60 { get; set; } = 0; // Vencido > 60 días
    public decimal SaldoVencido90 { get; set; } = 0; // Vencido > 90 días
    public decimal SaldoVencido180 { get; set; } = 0; // Vencido > 180 días
    
    public decimal SaldoPorVencer0_30 { get; set; } = 0; // 0-30 días
    public decimal SaldoPorVencer30_60 { get; set; } = 0; // 30-60 días
    public decimal SaldoPorVencer60_90 { get; set; } = 0; // 60-90 días
    
    public decimal SaldoTotal { get; set; } = 0;
    
    // Porcentajes (para análisis)
    public decimal PctVencido { get; set; } = 0;
    public decimal PctPorVencer { get; set; } = 0;
    
    // Relaciones
    public virtual Cliente? Cliente { get; set; }
}
