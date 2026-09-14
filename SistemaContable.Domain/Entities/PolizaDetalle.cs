using System;

namespace SistemaContable.Domain.Entities;

public class PolizaDetalle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PolizaId { get; set; }
    public Poliza Poliza { get; set; } = null!;
    public int NumeroPartida { get; set; }
    public Guid CuentaId { get; set; }
    public CatCuenta Cuenta { get; set; } = null!;
    public string? ConceptoPartida { get; set; }
    public decimal Debe { get; set; }
    public decimal Haber { get; set; }
    public string MonedaId { get; set; } = "MXN";
    public decimal TipoCambio { get; set; } = 1.000000m;
    public decimal ImporteExtranjero { get; set; }
    public string? CentroCostosId { get; set; }
    public Guid? UuidCfdi { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
