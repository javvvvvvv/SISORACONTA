using System;
using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;
using SistemaContable.Api.Export;
using Xunit;

namespace SistemaContable.Tests;

public class CleanExcelExporterTests
{
    [Fact]
    public void ExportarBalanza_GeneraExcel_ConFormulasSum()
    {
        // Arrange
        var exporter = new CleanExcelExporterService();
        var datos = new List<RenglonBalanzaExportDto>
        {
            new("101", "101.01", "Caja", 1000m, 500m, 200m, 1300m),
            new("102", "102.01", "Bancos", 5000m, 1000m, 3000m, 3000m)
        };

        // Act
        var excelBytes = exporter.ExportarBalanza(datos, "EMPRESA PRUEBA", 9, 2026);

        // Assert
        using var stream = new MemoryStream(excelBytes);
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheet("Balanza");

        // Fila 1 a 3 son cabeceras, 4 y 5 son datos, Fila 6 es suma.
        var cellTotalSaldoInicial = worksheet.Cell(6, 4);
        Assert.True(cellTotalSaldoInicial.HasFormula);
        Assert.Contains("SUM", cellTotalSaldoInicial.FormulaA1);

        var cellTotalCargos = worksheet.Cell(6, 5);
        Assert.True(cellTotalCargos.HasFormula);
        Assert.Contains("SUM", cellTotalCargos.FormulaA1);
    }
}
