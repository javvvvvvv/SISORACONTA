using System;
using System.Collections.Generic;

namespace SistemaContable.Domain.Entities;

public class CatCuenta
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntidadRfc { get; set; } = string.Empty;
    public required string CodigoCuenta { get; set; }
    public required string Nombre { get; set; }
    public int Nivel { get; set; }
    public char Naturaleza { get; set; }
    public Guid? CuentaPadreId { get; set; }
    public CatCuenta? CuentaPadre { get; set; }
    public required string CodigoAgrupadorSat { get; set; }
    public bool PermiteMovimientos { get; set; }
    public string MonedaId { get; set; } = "MXN";
    public bool Activa { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public uint Version { get; set; } // Row version / Concurrency token

    public ICollection<CatCuenta> Subcuentas { get; set; } = new List<CatCuenta>();
    public ICollection<PolizaDetalle> Movimientos { get; set; } = new List<PolizaDetalle>();
}
