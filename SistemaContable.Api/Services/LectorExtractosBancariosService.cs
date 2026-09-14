using System;
using System.Collections.Generic;
using System.IO;
using SistemaContable.Application.Reconciliation;

namespace SistemaContable.Api.Services;

public class LectorExtractosBancariosService
{
    public IEnumerable<MovimientoBancario> LeerCsv(Stream stream)
    {
        var movimientos = new List<MovimientoBancario>();
        using var reader = new StreamReader(stream);
        string? headerLine = reader.ReadLine(); // Saltar encabezado
        
        while (!reader.EndOfStream)
        {
            var line = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            var columns = line.Split(',');
            if (columns.Length >= 4)
            {
                if (DateOnly.TryParse(columns[0], out var fecha) && decimal.TryParse(columns[3], out var monto))
                {
                    movimientos.Add(new MovimientoBancario(
                        Id: Guid.NewGuid(),
                        Fecha: fecha,
                        ConceptoBancario: columns[2].Trim(),
                        ClaveRastreoSpei: columns[1].Trim(),
                        Monto: monto
                    ));
                }
            }
        }
        return movimientos;
    }
}
