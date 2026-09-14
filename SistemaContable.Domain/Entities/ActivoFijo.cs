using System;

namespace SistemaContable.Domain.Entities;

public class ActivoFijo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ClaveInterna { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string NumeroSerie { get; set; } = string.Empty;
    public decimal MontoOriginalInversion { get; set; }
    public DateTime FechaAdquisicion { get; set; }
    public DateTime FechaInicioUso { get; set; }
    public int VidaUtilMeses { get; set; }
    public decimal ValorResidual { get; set; }
    public decimal TasaFiscalAnual { get; set; } // Ejemplo: 0.25m para 25% (Equipo de Cómputo)
    
    // Referencias contables
    public string CuentaActivoId { get; set; } = string.Empty;
    public string CuentaDepreciacionAcumuladaId { get; set; } = string.Empty;
    public string CuentaGastoDepreciacionId { get; set; } = string.Empty;
    public string CentroCostosId { get; set; } = string.Empty;
    public string UuidCfdiCompra { get; set; } = string.Empty;
}
