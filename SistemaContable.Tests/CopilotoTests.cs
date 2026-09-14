using System;
using SistemaContable.Api.Services;
using Xunit;

namespace SistemaContable.Tests;

public class CopilotoTests
{
    [Fact]
    public void ValidarSeguridadSql_BloqueaConsultasDestructivas()
    {
        // Arrange
        var service = new CopilotoFinancieroService(null!);

        // Act & Assert
        // Debe lanzar UnauthorizedAccessException al detectar 'DROP'
        var exDrop = Assert.Throws<UnauthorizedAccessException>(() => 
            service.ValidarSeguridadSql("SELECT * FROM polizas; DROP TABLE polizas;")
        );
        Assert.Contains("destructivo", exDrop.Message);

        var exUpdate = Assert.Throws<UnauthorizedAccessException>(() => 
            service.ValidarSeguridadSql("UPDATE polizas SET total = 0")
        );
        Assert.Contains("destructivo", exUpdate.Message);
        
        var exNoSelect = Assert.Throws<UnauthorizedAccessException>(() => 
            service.ValidarSeguridadSql("WITH CTE AS (SELECT * FROM a) SELECT * FROM CTE")
        );
        Assert.Contains("comenzar obligatoriamente", exNoSelect.Message);
    }
}
