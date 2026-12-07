namespace SistemaContable.Domain.Entities;

/// <summary>
/// Representa un proveedor del negocio
/// Integrado con SAT (RFC, EFOS)
/// </summary>
public class Proveedor : BaseEntity
{
    public required string RFC { get; set; }
    public required string RazonSocial { get; set; }
    public string? NombreComercial { get; set; }
    
    // Datos SAT
    public string? RegimenFiscal { get; set; }
    public bool EnEFOS { get; set; } = false; // Empresas fabricantes de objetos suntuarios
    public bool EnListaNegra { get; set; } = false;
    public DateTime? FechaVerificacionSAT { get; set; }
    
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
    
    // Datos bancarios
    public string? NombreBanco { get; set; }
    public string? NumeroCuenta { get; set; }
    public string? NumeroClabe { get; set; }
    public string? Moneda { get; set; }
    
    // Condiciones comerciales
    public int DiasCredito { get; set; } = 0;
    public decimal LimiteCredito { get; set; } = 0;
    public decimal SaldoActual { get; set; } = 0;
    public decimal SaldoVencido { get; set; } = 0;
    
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
    public virtual ICollection<OrdenCompra> OrdenesCompra { get; set; } = [];
    public virtual ICollection<AuxiliarProveedor> Auxiliares { get; set; } = [];
}

/// <summary>
/// Auxiliar de proveedores (DIOT - Compras)
/// </summary>
public class AuxiliarProveedor : BaseEntity
{
    public required Guid ProveedorId { get; set; }
    public required Guid PolizaId { get; set; }
    
    public DateTime FechaOperacion { get; set; }
    public string Concepto { get; set; } = string.Empty;
    
    public decimal TotalOperacion { get; set; }
    public decimal BaseImponible { get; set; }
    public decimal IVA { get; set; }
    public decimal IEPS { get; set; }
    public decimal OtrosImpuestos { get; set; }
    
    public string TipoTercero { get; set; } = "Residente"; // Residente, NoResidente
    public string TipoOperacion { get; set; } = "Compra"; // Compra, Servicio, Importación
    
    // Relaciones
    public virtual Proveedor? Proveedor { get; set; }
    public virtual Poliza? Poliza { get; set; }
}
