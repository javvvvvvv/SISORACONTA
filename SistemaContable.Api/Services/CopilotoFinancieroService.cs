using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;

namespace SistemaContable.Api.Services;

public class CopilotoResponse
{
    public string Explicacion { get; set; } = string.Empty;
    public List<Dictionary<string, object>> Datos { get; set; } = new();
    public string QueryGenerado { get; set; } = string.Empty;
}

public class CopilotoFinancieroService
{
    private readonly AppDbContext _db;

    public CopilotoFinancieroService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<CopilotoResponse> ConsultarAsync(string prompt, string tenantRfc)
    {
        // 1. Simulación de IA (Text-to-SQL)
        // En un escenario real, mandaríamos el prompt + esquema (cat_cuentas, polizas, poliza_detalles)
        // a un LLM como Gemini, OpenAI o Claude y obtendríamos el SQL.
        string sqlGenerado = GenerarSqlDesdeLlmMock(prompt, tenantRfc);

        // 2. Validación y Seguridad (Filtro Anti-Inyección / Destructivo)
        ValidarSeguridadSql(sqlGenerado);

        // 3. Ejecución Aislada de Solo Lectura
        var resultados = new List<Dictionary<string, object>>();
        
        // Se usaría ADO.NET DbConnection nativo desde EF Core
        using var connection = _db.Database.GetDbConnection();
        await connection.OpenAsync();
        
        using var command = connection.CreateCommand();
        command.CommandText = sqlGenerado;
        // Dependiendo del RBAC podríamos forzar SET SESSION CHARACTERISTICS AS TRANSACTION READ ONLY
        // u opciones nativas de pgsql.

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.GetValue(i);
            }
            resultados.Add(row);
        }

        return new CopilotoResponse
        {
            Explicacion = $"He analizado la información financiera basándome en tu consulta: '{prompt}'. Aquí están los resultados de las cuentas o entidades solicitadas.",
            QueryGenerado = sqlGenerado,
            Datos = resultados
        };
    }

    public void ValidarSeguridadSql(string sql)
    {
        var sqlLower = sql.ToLowerInvariant();
        
        // Bloqueo estricto de palabras clave mutativas o peligrosas
        var blockedKeywords = new[] { 
            "insert ", "update ", "delete ", "drop ", "truncate ", "alter ", "create ", "replace ", "grant ", "revoke ", "exec ", "execute "
        };

        foreach (var word in blockedKeywords)
        {
            if (sqlLower.Contains(word))
            {
                throw new UnauthorizedAccessException($"Violación de Seguridad: La consulta intentó ejecutar un comando destructivo o no permitido ({word.Trim()}). Solo se permiten sentencias SELECT.");
            }
        }

        if (!sqlLower.TrimStart().StartsWith("select"))
        {
            throw new UnauthorizedAccessException("Violación de Seguridad: La consulta debe comenzar obligatoriamente con la cláusula SELECT.");
        }
    }

    private string GenerarSqlDesdeLlmMock(string prompt, string tenantRfc)
    {
        // Simulamos la respuesta de la IA basada en las preguntas de ejemplo del usuario.
        if (prompt.Contains("gastos que más crecieron") || prompt.Contains("administración"))
        {
            return $"SELECT c.\"Nombre\", SUM(d.\"Debe\") as \"GastoTotal\" FROM \"PolizaDetalles\" d JOIN \"Polizas\" p ON d.\"PolizaId\" = p.\"Id\" JOIN \"CatCuentas\" c ON d.\"CuentaId\" = c.\"Id\" WHERE p.\"EntidadRfc\" = '{tenantRfc}' AND c.\"CodigoAgrupadorSat\" LIKE '601%' GROUP BY c.\"Nombre\" ORDER BY \"GastoTotal\" DESC LIMIT 3;";
        }
        
        if (prompt.Contains("proveedores a los que les hemos pagado"))
        {
            return $"SELECT d.\"ConceptoPartida\" as \"Proveedor\", SUM(d.\"Haber\") as \"TotalPagado\" FROM \"PolizaDetalles\" d JOIN \"Polizas\" p ON d.\"PolizaId\" = p.\"Id\" JOIN \"CatCuentas\" c ON d.\"CuentaId\" = c.\"Id\" WHERE p.\"EntidadRfc\" = '{tenantRfc}' AND c.\"CodigoAgrupadorSat\" LIKE '201%' GROUP BY d.\"ConceptoPartida\" HAVING SUM(d.\"Haber\") > 200000;";
        }
        
        if (prompt.Contains("saldo insoluto total") || prompt.Contains("60 días"))
        {
            return $"SELECT c.\"Nombre\" as \"Cliente\", SUM(d.\"Debe\" - d.\"Haber\") as \"SaldoInsoluto\" FROM \"PolizaDetalles\" d JOIN \"Polizas\" p ON d.\"PolizaId\" = p.\"Id\" JOIN \"CatCuentas\" c ON d.\"CuentaId\" = c.\"Id\" WHERE p.\"EntidadRfc\" = '{tenantRfc}' AND c.\"CodigoAgrupadorSat\" LIKE '105%' GROUP BY c.\"Nombre\" HAVING SUM(d.\"Debe\" - d.\"Haber\") > 0;";
        }
        
        // Fallback or generic select
        return $"SELECT 'Sin resultados específicos' as \"Mensaje\"";
    }
}
