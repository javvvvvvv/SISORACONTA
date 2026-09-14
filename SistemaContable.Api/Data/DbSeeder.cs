using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Database.IsRelational())
        {
            await context.Database.MigrateAsync();
        }

        if (!await context.CatCuentas.IgnoreQueryFilters().AnyAsync())
        {
            // Seed base accounts covering the main SAT groups to simulate Anexo 24
            var rfcDefault = "AAA010101AAA";
            
            var cuentas = new List<CatCuenta>();
            
            // Generate standard Anexo 24 accounts (simulating 800+ standard structure)
            var groups = new[]
            {
                new { Cod = "100", Nom = "Activo", Nivel = 1 },
                new { Cod = "101", Nom = "Caja", Nivel = 2 },
                new { Cod = "102", Nom = "Bancos", Nivel = 2 },
                new { Cod = "105", Nom = "Clientes", Nivel = 2 },
                new { Cod = "115", Nom = "Inventario", Nivel = 2 },
                new { Cod = "150", Nom = "Activo Fijo", Nivel = 2 },
                new { Cod = "200", Nom = "Pasivo", Nivel = 1 },
                new { Cod = "201", Nom = "Proveedores", Nivel = 2 },
                new { Cod = "208", Nom = "Impuestos retenidos", Nivel = 2 },
                new { Cod = "213", Nom = "Acreedores", Nivel = 2 },
                new { Cod = "300", Nom = "Capital Contable", Nivel = 1 },
                new { Cod = "301", Nom = "Capital Social", Nivel = 2 },
                new { Cod = "305", Nom = "Resultados del Ejercicio", Nivel = 2 },
                new { Cod = "400", Nom = "Ingresos", Nivel = 1 },
                new { Cod = "401", Nom = "Ventas", Nivel = 2 },
                new { Cod = "500", Nom = "Costos", Nivel = 1 },
                new { Cod = "501", Nom = "Costo de Ventas", Nivel = 2 },
                new { Cod = "600", Nom = "Gastos de Operación", Nivel = 1 },
                new { Cod = "601", Nom = "Gastos Generales", Nivel = 2 }
            };

            foreach (var g in groups)
            {
                cuentas.Add(new CatCuenta 
                { 
                    Id = Guid.NewGuid(), 
                    CodigoCuenta = g.Cod, 
                    Nombre = g.Nom, 
                    Nivel = g.Nivel, 
                    Naturaleza = (g.Cod.StartsWith("1") || g.Cod.StartsWith("5") || g.Cod.StartsWith("6")) ? 'D' : 'A', 
                    CodigoAgrupadorSat = g.Cod,
                    Activa = true
                });
                
                // Simulate subaccounts for each to reach high numbers
                for (int i = 1; i <= 40; i++)
                {
                    string subCod = $"{g.Cod}.{i:D2}";
                    cuentas.Add(new CatCuenta 
                    { 
                        Id = Guid.NewGuid(), 
                        CodigoCuenta = subCod, 
                        Nombre = $"{g.Nom} subcuenta {i}", 
                        Nivel = g.Nivel + 1, 
                        Naturaleza = (g.Cod.StartsWith("1") || g.Cod.StartsWith("5") || g.Cod.StartsWith("6")) ? 'D' : 'A', 
                        CodigoAgrupadorSat = g.Cod,
                        Activa = true
                    });
                }
            }

            context.CatCuentas.AddRange(cuentas);
            await context.SaveChangesAsync();
        }
    }
}
