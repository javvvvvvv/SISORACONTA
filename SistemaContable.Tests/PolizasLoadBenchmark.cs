using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Tests.Benchmarks;

[MemoryDiagnoser]
public class PolizasLoadBenchmark
{
    private AppDbContext _db;
    private List<Poliza> _polizasLote;

    [GlobalSetup]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options, null);
        
        // Simular cuenta de banco y gasto
        var cuentaBancoId = Guid.NewGuid();
        var cuentaGastoId = Guid.NewGuid();

        _polizasLote = new List<Poliza>();

        for (int i = 0; i < 5000; i++)
        {
            var p = new Poliza
            {
                Id = Guid.NewGuid(),
                EntidadRfc = "AAA010101AAA",
                Ejercicio = 2026,
                Periodo = 9,
                Tipo = TipoPoliza.Diario,
                Fecha = new DateOnly(2026, 9, 15),
                Concepto = $"Poliza Lote {i}"
            };

            for (int j = 0; j < 2; j++)
            {
                p.Detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = cuentaGastoId, Debe = 500, Haber = 0 });
                p.Detalles.Add(new PolizaDetalle { Id = Guid.NewGuid(), CuentaId = cuentaBancoId, Debe = 0, Haber = 500 });
            }

            _polizasLote.Add(p);
        }
    }

    [Benchmark]
    public async Task Ingesta5000Polizas_20000Partidas()
    {
        _db.Polizas.AddRange(_polizasLote);
        await _db.SaveChangesAsync();
    }
}
