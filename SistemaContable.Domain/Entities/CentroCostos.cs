using System;

namespace SistemaContable.Domain.Entities;

public class CentroCostos
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int Nivel { get; set; }
    public Guid? PadreId { get; set; }
    public bool Activo { get; set; } = true;
}
