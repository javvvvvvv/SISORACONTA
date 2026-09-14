using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace SistemaContable.Infrastructure.Services;

public record RenglonBalanzaDto(
    string CodigoCuenta,
    string CodigoAgrupadorSat,
    decimal SaldoInicial,
    decimal TotalCargos,
    decimal TotalAbonos,
    decimal SaldoFinal
);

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
