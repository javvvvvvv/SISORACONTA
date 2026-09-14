using System;
using System.ComponentModel.DataAnnotations;

namespace SistemaContable.Domain.Entities;

public class TenantCsd
{
    [Key]
    public string EntidadRfc { get; set; } = null!;
    
    public string NumeroSerie { get; set; } = null!;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    
    public byte[] CerBytes { get; set; } = Array.Empty<byte>();
    public byte[] KeyBytes { get; set; } = Array.Empty<byte>();
    
    // In a real scenario, the password should be encrypted via KMS.
    // Here we'll store it in a secure way if possible, or just encrypted with symmetric key.
    public string KeyPasswordEncrypted { get; set; } = string.Empty;
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
