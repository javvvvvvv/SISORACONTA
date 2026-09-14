using System;

namespace SistemaContable.Domain.Enums;

public enum TipoObligacion
{
    PagoProvisionalISR = 1,
    DIOT = 2,
    BalanzaSAT = 3,
    DeclaracionAnual = 4,
    PagoProvisionalIVA = 5,
    NominaImpuestoEstatal = 6
}

public enum EstadoTarea
{
    Pendiente = 1,
    EnRevision = 2,
    Completada = 3
}
