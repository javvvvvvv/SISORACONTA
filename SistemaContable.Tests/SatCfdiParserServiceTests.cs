using System.IO;
using System.Text;
using SistemaContable.Infrastructure.Services;
using Xunit;

namespace SistemaContable.Tests;

public class SatCfdiParserServiceTests
{
    [Fact]
    public void ParsearXml_MontosDecimales_SinPerdidaDeCentavos()
    {
        // Arrange
        var xml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<cfdi:Comprobante xmlns:cfdi=""http://www.sat.gob.mx/cfd/4"" Version=""4.0"" SubTotal=""12345.67"" Total=""14320.98"" Moneda=""MXN"" TipoDeComprobante=""I"" MetodoPago=""PUE"" FormaPago=""01"">
  <cfdi:Emisor Rfc=""EKU9003173C9"" Nombre=""EMPRESA KURI"" RegimenFiscal=""601""/>
  <cfdi:Receptor Rfc=""XAXX010101000"" Nombre=""PUBLICO EN GENERAL"" DomicilioFiscalReceptor=""12345"" RegimenFiscalReceptor=""616"" UsoCFDI=""S01""/>
  <cfdi:Conceptos>
    <cfdi:Concepto Importe=""12345.67"" ValorUnitario=""12345.67"" Descripcion=""Servicio"" ClaveProdServ=""84111506"" Cantidad=""1"" ClaveUnidad=""ACT""/>
  </cfdi:Conceptos>
  <cfdi:Impuestos TotalImpuestosTrasladados=""1975.31"">
    <cfdi:Traslados>
      <cfdi:Traslado Base=""12345.67"" Impuesto=""002"" TipoFactor=""Tasa"" TasaOCuota=""0.160000"" Importe=""1975.31""/>
    </cfdi:Traslados>
  </cfdi:Impuestos>
  <cfdi:Complemento>
    <tfd:TimbreFiscalDigital xmlns:tfd=""http://www.sat.gob.mx/TimbreFiscalDigital"" Version=""1.1"" UUID=""12345678-1234-1234-1234-123456789012""/>
  </cfdi:Complemento>
</cfdi:Comprobante>";

        var service = new SatCfdiParserService();
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));

        // Act
        var result = service.ParsearXml(stream);

        // Assert
        Assert.Equal(12345.67m, result.Subtotal);
        Assert.Equal(14320.98m, result.Total);
        Assert.Equal(1975.31m, result.IvaTrasladado);
        Assert.Equal(0m, result.RetencionIsr);
        Assert.Equal(0m, result.RetencionIva);
        Assert.Equal("12345678-1234-1234-1234-123456789012", result.Uuid);
    }
}
