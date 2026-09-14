using System.Collections.Generic;
using SistemaContable.Api.Services;
using Xunit;

namespace SistemaContable.Tests;

public class FiscalTests
{
    [Fact]
    public void CalcularImpuestosMensuales_DescuentaCanceladosYNotasDeCredito()
    {
        // Arrange
        var service = new DeterminacionIvaService();
        var cfdis = new List<CfdiFacturaDto>
        {
            // Factura normal, cobrada y pagada
            new("A", 1000m, 160m, 0m, EsCobrado: true, EsPagado: true, Cancelado: false, "I"),
            // Factura cancelada (debe ignorarse por completo)
            new("B", 500m, 80m, 0m, EsCobrado: true, EsPagado: true, Cancelado: true, "I"),
            // Nota de crédito cobrada y pagada (tipo E)
            new("C", 200m, 32m, 0m, EsCobrado: true, EsPagado: true, Cancelado: false, "E")
        };

        // Act
        var result = service.CalcularImpuestosMensuales(cfdis);

        // Assert
        // Base16 debe ser: 1000 (I) - 200 (E) = 800
        Assert.Equal(800m, result.Base16);
        // IVA Trasladado Cobrado debe ser: 160 (I) - 32 (E) = 128
        Assert.Equal(128m, result.IvaTrasladadoCobrado);
        // IVA Acreditable Pagado debe ser: 160 (I) - 32 (E) = 128
        Assert.Equal(128m, result.IvaAcreditablePagado);
        // Iva Neto: 128 - 128 = 0
        Assert.Equal(0m, result.IvaNeto);
    }
}
