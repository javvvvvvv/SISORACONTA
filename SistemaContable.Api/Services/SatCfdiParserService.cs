using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace SistemaContable.Infrastructure.Services;

public record CfdiMetadatos(
    string Uuid,
    string RfcEmisor,
    string NombreEmisor,
    string RfcReceptor,
    string NombreReceptor,
    string MetodoPago, // PUE o PPD
    string FormaPago, // 01, 02, 03, 04, etc.
    decimal Subtotal,
    decimal Total,
    decimal IvaTrasladado,
    decimal RetencionIsr,
    decimal RetencionIva,
    string TipoDeComprobante, // I (Ingreso), E (Egreso), P (Pago), N (Nómina)
    List<CfdiDocumentoRelacionado> DocumentosRelacionados
);

public record CfdiDocumentoRelacionado(
    string IdDocumento, // UUID de la factura relacionada
    decimal ImportePagado,
    decimal ImporteSaldoInsoluto,
    decimal IvaTrasladadoBase,
    decimal IvaTrasladadoImporte
);

public class SatCfdiParserService
{
    private static readonly XNamespace Cfdi40 = "http://www.sat.gob.mx/cfd/4";
    private static readonly XNamespace Tfd = "http://www.sat.gob.mx/TimbreFiscalDigital";
    private static readonly XNamespace Pago20 = "http://www.sat.gob.mx/Pagos20";

    public CfdiMetadatos ParsearXml(Stream xmlStream)
    {
        var doc = XDocument.Load(xmlStream);
        var root = doc.Root ?? throw new InvalidOperationException("Estructura XML vacía o inválida.");

        var timbre = doc.Descendants(Tfd + "TimbreFiscalDigital").FirstOrDefault();
        var uuid = timbre?.Attribute("UUID")?.Value
            ?? throw new InvalidOperationException("El comprobante XML carece del nodo TimbreFiscalDigital (UUID).");

        var emisor = root.Element(Cfdi40 + "Emisor");
        var receptor = root.Element(Cfdi40 + "Receptor");

        var doctosRelacionados = new List<CfdiDocumentoRelacionado>();
        foreach (var docto in doc.Descendants(Pago20 + "DoctoRelacionado"))
        {
            var impPagado = decimal.Parse(docto.Attribute("ImpPagado")?.Value ?? "0");
            var impSaldoInsoluto = decimal.Parse(docto.Attribute("ImpSaldoInsoluto")?.Value ?? "0");

            // Extraer desglose de IVA del pago si existe en nodo TrasladosDR
            var trasladoDr = docto.Descendants(Pago20 + "TrasladoDR")
                .FirstOrDefault(t => t.Attribute("ImpuestoDR")?.Value == "002");
            var ivaBase = decimal.Parse(trasladoDr?.Attribute("BaseDR")?.Value ?? "0");
            var ivaImporte = decimal.Parse(trasladoDr?.Attribute("ImporteDR")?.Value ?? "0");

            doctosRelacionados.Add(new CfdiDocumentoRelacionado(
                IdDocumento: docto.Attribute("IdDocumento")?.Value ?? string.Empty,
                ImportePagado: impPagado,
                ImporteSaldoInsoluto: impSaldoInsoluto,
                IvaTrasladadoBase: ivaBase,
                IvaTrasladadoImporte: ivaImporte
            ));
        }

        return new CfdiMetadatos(
            Uuid: uuid.ToUpperInvariant(),
            RfcEmisor: emisor?.Attribute("Rfc")?.Value ?? string.Empty,
            NombreEmisor: emisor?.Attribute("Nombre")?.Value ?? string.Empty,
            RfcReceptor: receptor?.Attribute("Rfc")?.Value ?? string.Empty,
            NombreReceptor: receptor?.Attribute("Nombre")?.Value ?? string.Empty,
            MetodoPago: root.Attribute("MetodoPago")?.Value ?? string.Empty,
            FormaPago: root.Attribute("FormaPago")?.Value ?? string.Empty,
            Subtotal: decimal.Parse(root.Attribute("SubTotal")?.Value ?? "0"),
            Total: decimal.Parse(root.Attribute("Total")?.Value ?? "0"),
            IvaTrasladado: ExtraerImpuesto(doc, "002", esRetencion: false),
            RetencionIsr: ExtraerImpuesto(doc, "001", esRetencion: true),
            RetencionIva: ExtraerImpuesto(doc, "002", esRetencion: true),
            TipoDeComprobante: root.Attribute("TipoDeComprobante")?.Value ?? "I",
            DocumentosRelacionados: doctosRelacionados
        );
    }

    private decimal ExtraerImpuesto(XDocument doc, string claveImpuesto, bool esRetencion)
    {
        var nombreNodo = esRetencion ? "Retencion" : "Traslado";
        var atributoImpuesto = esRetencion ? "Impuesto" : "Impuesto";

        var nodos = doc.Descendants(Cfdi40 + nombreNodo)
            .Where(n => n.Attribute(atributoImpuesto)?.Value == claveImpuesto);

        return nodos.Sum(n => decimal.Parse(n.Attribute("Importe")?.Value ?? "0"));
    }
}
