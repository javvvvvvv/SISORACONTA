using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;

namespace SistemaContable.Api.Export;

public record RenglonBalanzaExportDto(
    string CodigoCuenta,
    string CodigoAgrupadorSat,
    string NombreCuenta,
    decimal SaldoInicial,
    decimal Cargos,
    decimal Abonos,
    decimal SaldoFinal
);

public class CleanExcelExporterService
{
    public byte[] ExportarBalanza(IEnumerable<RenglonBalanzaExportDto> datos, string razonSocial, int periodo, int ejercicio)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Balanza");

        // Fila 1: Metadatos en celdas separadas (SIN combinar celdas)
        worksheet.Cell(1, 1).Value = "Entidad:";
        worksheet.Cell(1, 2).Value = razonSocial;
        worksheet.Cell(1, 4).Value = "Periodo:";
        worksheet.Cell(1, 5).Value = $"{periodo:D2}/{ejercicio}";

        // Fila 3: Encabezados técnicos tabulares
        string[] headers = [
            "Código Cuenta",
            "Agrupador SAT",
            "Nombre Cuenta",
            "Saldo Inicial",
            "Cargos",
            "Abonos",
            "Saldo Final"
        ];

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cell(3, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E293B");
            cell.Style.Font.FontColor = XLColor.White;
        }

        int fila = 4;
        foreach (var item in datos)
        {
            // Formatear códigos explícitamente como texto para evitar truncado de ceros a la izquierda
            worksheet.Cell(fila, 1).Style.NumberFormat.Format = "@";
            worksheet.Cell(fila, 1).SetValue(item.CodigoCuenta);
            worksheet.Cell(fila, 2).Style.NumberFormat.Format = "@";
            worksheet.Cell(fila, 2).SetValue(item.CodigoAgrupadorSat);
            worksheet.Cell(fila, 3).Style.NumberFormat.Format = "@";
            worksheet.Cell(fila, 3).SetValue(item.NombreCuenta);

            // Números con formato monetario estandarizado
            worksheet.Cell(fila, 4).SetValue(item.SaldoInicial).Style.NumberFormat.Format = "$#,##0.00";
            worksheet.Cell(fila, 5).SetValue(item.Cargos).Style.NumberFormat.Format = "$#,##0.00";
            worksheet.Cell(fila, 6).SetValue(item.Abonos).Style.NumberFormat.Format = "$#,##0.00";
            worksheet.Cell(fila, 7).SetValue(item.SaldoFinal).Style.NumberFormat.Format = "$#,##0.00";

            fila++;
        }

        // Fila de Totales con fórmulas aritméticas VIVAS (no valores estáticos)
        worksheet.Cell(fila, 3).Value = "SUMAS TOTALES:";
        worksheet.Cell(fila, 3).Style.Font.Bold = true;

        worksheet.Cell(fila, 4).FormulaA1 = $"=SUM(D4:D{fila - 1})";
        worksheet.Cell(fila, 5).FormulaA1 = $"=SUM(E4:E{fila - 1})";
        worksheet.Cell(fila, 6).FormulaA1 = $"=SUM(F4:F{fila - 1})";
        worksheet.Cell(fila, 7).FormulaA1 = $"=SUM(G4:G{fila - 1})";

        for (int c = 4; c <= 7; c++)
        {
            worksheet.Cell(fila, c).Style.Font.Bold = true;
            worksheet.Cell(fila, c).Style.NumberFormat.Format = "$#,##0.00";
            worksheet.Cell(fila, c).Style.Border.TopBorder = XLBorderStyleValues.Thin;
            worksheet.Cell(fila, c).Style.Border.BottomBorder = XLBorderStyleValues.Double;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
