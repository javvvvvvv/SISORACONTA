using System;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Domain.Entities;

public class TareaFiscal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string EntidadRfc { get; set; }
    public required string Titulo { get; set; }
    public TipoObligacion TipoObligacion { get; set; }
    public DateTimeOffset FechaLimite { get; set; }
    public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;
    public Guid? AsignadoAUsuarioId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class Timesheet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UsuarioId { get; set; }
    public required string EntidadRfc { get; set; }
    public DateTimeOffset Fecha { get; set; } = DateTimeOffset.UtcNow;
    public int MinutosInvertidos { get; set; }
    public required string DescripcionActividad { get; set; }
}

public class DocumentoCliente
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string EntidadRfc { get; set; }
    public required string NombreArchivo { get; set; }
    public required string RutaAlmacenamiento { get; set; }
    public string TipoDocumento { get; set; } = "FacturaGasto"; // FacturaGasto, ComprobanteExtranjero, LineaCaptura
    public DateTimeOffset FechaSubida { get; set; } = DateTimeOffset.UtcNow;
    public bool ProcesadoPorContador { get; set; } = false;
}
