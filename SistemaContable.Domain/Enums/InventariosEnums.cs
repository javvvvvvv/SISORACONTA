using System;

namespace SistemaContable.Domain.Enums;

public enum MetodoValuacion
{
    PEPS = 1,
    CostoPromedio = 2
}

public enum TipoMovimientoKardex
{
    EntradaCompra = 1,
    SalidaVenta = 2,
    Merma = 3,
    Ajuste = 4
}
