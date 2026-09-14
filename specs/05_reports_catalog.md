# Especificación: Catálogo de Reportes, Balanzas Anexo 24 y Exportador Dinámico en C#

## 1. Generador del XML de Balanza de Comprobación del SAT (Anexo 24)

```csharp
namespace SistemaContable.Infrastructure.Services;

using System.Xml.Linq;
using SistemaContable.Domain.Entities;

public class BalanzaSatXmlGeneratorService
{
    private static readonly XNamespace Bce = "http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/BalanzaComprobacion";

    public string GenerarXmlBalanza(
        string rfc,
        int ejercicio,
        int mes,
        string tipoEnvio, // "N" (Normal) o "C" (Complementaria)
        IEnumerable<RenglonBalanzaDto> cuentas)
    {
        var doc = new XDocument(
            new XDeclaration("1.0", "UTF-8", "yes")
        );

        var root = new XElement(Bce + "Balanza",
            new XAttribute("Version", "1.3"),
            new XAttribute("RFC", rfc),
            new XAttribute("TotalCtas", cuentas.Count()),
            new XAttribute("Mes", mes.ToString("D2")),
            new XAttribute("Anio", ejercicio),
            new XAttribute("TipoEnvio", tipoEnvio)
        );

        foreach (var cta in cuentas)
        {
            var ctaElem = new XElement(Bce + "Ctas",
                new XAttribute("NumCta", cta.CodigoCuenta),
                new XAttribute("CodAgrup", cta.CodigoAgrupadorSat),
                new XAttribute("SaldoIni", cta.SaldoInicial.ToString("F2")),
                new XAttribute("Debe", cta.TotalCargos.ToString("F2")),
                new XAttribute("Haber", cta.TotalAbonos.ToString("F2")),
                new XAttribute("SaldoFin", cta.SaldoFinal.ToString("F2"))
            );
            root.Add(ctaElem);
        }

        doc.Add(root);
        return doc.ToString();
    }
}

public record RenglonBalanzaDto(
    string CodigoCuenta,
    string CodigoAgrupadorSat,
    decimal SaldoInicial,
    decimal TotalCargos,
    decimal TotalAbonos,
    decimal SaldoFinal
);
```

## 2. Inspección en Profundidad Bidireccional (Drill-Down de 3 Niveles)

Toda cifra mostrada en estados financieros y balanzas es interactiva:
- **Nivel 1**: Al hacer clic en un saldo acumulado del Balance General o Estado de Resultados, se despliega un panel lateral con el libro mayor de las subcuentas analíticas que componen el importe.
- **Nivel 2**: Al hacer clic en una subcuenta analítica, la vista se expande para mostrar las partidas individuales de póliza del periodo contable.
- **Nivel 3**: Al pulsar un renglón de partida, el sistema abre la póliza contable original en la estación en pantalla dividida (*split-screen*) con el documento fiscal fuente PDF/XML activo.

## 3. Exportador Universal Limpio a Hojas de Cálculo (ClosedXML en C#)

```csharp
namespace SistemaContable.Infrastructure.Export;

using ClosedXML.Excel;
using SistemaContable.Application.Dtos;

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
            worksheet.Cell(fila, 1).SetValue(item.CodigoCuenta).SetDataType(XLDataType.Text);
            worksheet.Cell(fila, 2).SetValue(item.CodigoAgrupadorSat).SetDataType(XLDataType.Text);
            worksheet.Cell(fila, 3).SetValue(item.NombreCuenta).SetDataType(XLDataType.Text);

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

public record RenglonBalanzaExportDto(
    string CodigoCuenta,
    string CodigoAgrupadorSat,
    string NombreCuenta,
    decimal SaldoInicial,
    decimal Cargos,
    decimal Abonos,
    decimal SaldoFinal
);
```
