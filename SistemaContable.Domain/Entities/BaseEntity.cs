namespace SistemaContable.Domain.Entities;

/// <summary>
/// Base class for all domain entities
/// Provides common properties like Id, audit fields, and multi-tenancy support
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    // Multi-tenancy
    public string EntidadRfc { get; set; } = string.Empty;
    
    // Audit
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    
    // Concurrency
    public uint Version { get; set; } // Row version / Optimistic locking
    
    // Soft delete
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
}
