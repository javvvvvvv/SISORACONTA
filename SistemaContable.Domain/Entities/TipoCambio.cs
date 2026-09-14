using System;

namespace SistemaContable.Domain.Entities;

public class TipoCambio
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string MonedaId { get; set; } // "USD", "EUR"
    public DateOnly Fecha { get; set; }
    public decimal ValorFIX { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
