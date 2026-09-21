namespace SistemaContable.Domain.Entities;

public class Notificacion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntidadRfc { get; set; } = null!; // Tenant
    public string UsuarioId { get; set; } = null!; // Destinatario
    public string Titulo { get; set; } = null!;
    public string Mensaje { get; set; } = null!;
    public string? LinkUrl { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public bool Leida { get; set; }
}
