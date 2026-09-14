using System;

namespace SistemaContable.Domain.Entities;

public class PresupuestoCuenta
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CuentaId { get; set; } = string.Empty;
    public string CentroCostosId { get; set; } = string.Empty;
    public int Ejercicio { get; set; }
    public int Mes { get; set; }
    public decimal MontoPresupuestado { get; set; }
}
