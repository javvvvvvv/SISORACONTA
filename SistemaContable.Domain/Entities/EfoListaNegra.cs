namespace SistemaContable.Domain.Entities;
using System;

public class EfoListaNegra
{
    public required string Rfc { get; set; }
    public required string NombreRazonSocial { get; set; }
    public required string Situacion { get; set; } // Presunto, Definitivo, Desvirtuado, Sentencia Favorable
    public DateOnly FechaPublicacionDof { get; set; }
}
