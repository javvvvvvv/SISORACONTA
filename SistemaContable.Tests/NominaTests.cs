using System;
using System.Collections.Generic;
using SistemaContable.Api.Services;
using Xunit;

namespace SistemaContable.Tests;

public class NominaTests
{
    [Fact]
    public void ContabilizadorNominaService_CuadrePerfecto()
    {
        // Arrange
        var service = new ContabilizadorNominaService();
        var recibos = new List<ReciboNominaResult>();

        // Simular 100 empleados procesados
        for (int i = 0; i < 100; i++)
        {
            // Mezclar departamentos para verificar agrupación
            string depto = i % 2 == 0 ? "Ventas" : "Administración";

            recibos.Add(new ReciboNominaResult
            {
                Departamento = depto,
                SueldosGravados = 10000m + (i * 10), // Variaciones decimales
                RetencionIsr = 1500m + (i * 2),
                RetencionImss = 300m + i,
                NetoPagado = (10000m + (i * 10)) - (1500m + (i * 2)) - (300m + i),
                TotalPercepciones = 10000m + (i * 10),
                TotalDeducciones = (1500m + (i * 2)) + (300m + i)
            });
        }

        // Act
        var poliza = service.ContabilizarLote(recibos, "AAA010101AAA", 2026, 9);

        // Assert
        Assert.NotNull(poliza);
        Assert.True(poliza.Detalles.Count > 0, "Debe haber detalles generados.");
        
        // Verifica partida doble perfecta
        decimal totalDebe = 0;
        decimal totalHaber = 0;
        foreach (var det in poliza.Detalles)
        {
            totalDebe += det.Debe;
            totalHaber += det.Haber;
        }

        Assert.Equal(totalDebe, totalHaber);
        Assert.True(poliza.ValidarPartidaDoble());
        
        // Verifica montos generales de uno de los departamentos
        // Ventas tiene 50 empleados
    }
}
