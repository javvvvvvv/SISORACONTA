using System;

namespace SistemaContable.Domain.Entities;

public class ReglaContabilizacion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EntidadRfc { get; set; } = string.Empty;
    public string RfcContraparte { get; set; } = string.Empty;
    public string ClaveProdServSat { get; set; } = string.Empty;
    public Guid CuentaContableId { get; set; }
    public Guid? CentroCostosId { get; set; }
}
