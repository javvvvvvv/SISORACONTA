using System;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Domain.Entities;

public class ComentarioContextual
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntidadRfc { get; set; } = string.Empty;
    public string DestinoTipo { get; set; } = string.Empty; // "Poliza", "Cuenta", "Reporte"
    public Guid DestinoId { get; set; } 
    public string Contenido { get; set; } = string.Empty;
    public string AutorId { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public EstadoComentario Estado { get; set; } = EstadoComentario.Abierto;
}

public class TareaColaborativa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntidadRfc { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string AsignadoAId { get; set; } = string.Empty;
    public DateTime FechaLimite { get; set; }
    public EstadoTareaColaborativa Estado { get; set; } = EstadoTareaColaborativa.Pendiente;
}

public class MensajeChatInterno
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntidadRfc { get; set; } = string.Empty;
    public string Canal { get; set; } = "General";
    public string AutorId { get; set; } = string.Empty;
    public string ReceptorId { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;
    public bool Leido { get; set; } = false;
}
