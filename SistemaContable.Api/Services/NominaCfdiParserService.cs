using System.Xml.Linq;

namespace SistemaContable.Api.Services;

public class ReciboNominaResult
{
    public decimal SueldosGravados { get; set; }
    public decimal SueldosExentos { get; set; }
    public decimal AguinaldoGravado { get; set; }
    public decimal AguinaldoExento { get; set; }
    public decimal PrimaVacacionalGravada { get; set; }
    public decimal PrimaVacacionalExenta { get; set; }
    
    public decimal RetencionIsr { get; set; }
    public decimal RetencionImss { get; set; }
    public decimal RetencionInfonavit { get; set; }
    public decimal RetencionSindicato { get; set; }
    
    public decimal SubsidioEntregado { get; set; }
    
    public decimal TotalPercepciones { get; set; }
    public decimal TotalDeducciones { get; set; }
    public decimal TotalOtrosPagos { get; set; }
    public decimal NetoPagado { get; set; }
    
    public string Departamento { get; set; } = string.Empty;
}

public class NominaCfdiParserService
{
    public ReciboNominaResult ParseXml(string xmlContent)
    {
        var doc = XDocument.Parse(xmlContent);
        XNamespace cfdi = "http://www.sat.gob.mx/cfd/4";
        XNamespace nomina12 = "http://www.sat.gob.mx/nomina12";

        var comprobante = doc.Element(cfdi + "Comprobante");
        var complemento = comprobante?.Element(cfdi + "Complemento");
        var nomina = complemento?.Element(nomina12 + "Nomina");

        if (nomina == null) return new ReciboNominaResult();

        var result = new ReciboNominaResult();
        
        result.TotalPercepciones = decimal.Parse(nomina.Attribute("TotalPercepciones")?.Value ?? "0");
        result.TotalDeducciones = decimal.Parse(nomina.Attribute("TotalDeducciones")?.Value ?? "0");
        result.TotalOtrosPagos = decimal.Parse(nomina.Attribute("TotalOtrosPagos")?.Value ?? "0");
        result.NetoPagado = decimal.Parse(comprobante?.Attribute("Total")?.Value ?? "0");

        var receptor = nomina.Element(nomina12 + "Receptor");
        result.Departamento = receptor?.Attribute("Departamento")?.Value ?? "General";

        var percepcionesNode = nomina.Element(nomina12 + "Percepciones");
        if (percepcionesNode != null)
        {
            foreach (var p in percepcionesNode.Elements(nomina12 + "Percepcion"))
            {
                var tipo = p.Attribute("TipoPercepcion")?.Value;
                var gravado = decimal.Parse(p.Attribute("ImporteGravado")?.Value ?? "0");
                var exento = decimal.Parse(p.Attribute("ImporteExento")?.Value ?? "0");

                if (tipo == "001") // Sueldos
                {
                    result.SueldosGravados += gravado;
                    result.SueldosExentos += exento;
                }
                else if (tipo == "002") // Aguinaldo
                {
                    result.AguinaldoGravado += gravado;
                    result.AguinaldoExento += exento;
                }
                else if (tipo == "021") // Prima vacacional
                {
                    result.PrimaVacacionalGravada += gravado;
                    result.PrimaVacacionalExenta += exento;
                }
                // (Horas extra and others can be added similarly)
            }
        }

        var deduccionesNode = nomina.Element(nomina12 + "Deducciones");
        if (deduccionesNode != null)
        {
            foreach (var d in deduccionesNode.Elements(nomina12 + "Deduccion"))
            {
                var tipo = d.Attribute("TipoDeduccion")?.Value;
                var importe = decimal.Parse(d.Attribute("Importe")?.Value ?? "0");

                if (tipo == "001") result.RetencionImss += importe;
                else if (tipo == "002") result.RetencionIsr += importe;
                else if (tipo == "009" || tipo == "010") result.RetencionInfonavit += importe; // Préstamos
                else if (tipo == "011") result.RetencionSindicato += importe;
            }
        }

        var otrosPagosNode = nomina.Element(nomina12 + "OtrosPagos");
        if (otrosPagosNode != null)
        {
            foreach (var op in otrosPagosNode.Elements(nomina12 + "OtroPago"))
            {
                var tipo = op.Attribute("TipoOtroPago")?.Value;
                if (tipo == "002") // Subsidio para el empleo
                {
                    var subsidioNode = op.Element(nomina12 + "SubsidioAlEmpleo");
                    if (subsidioNode != null)
                    {
                        result.SubsidioEntregado += decimal.Parse(subsidioNode.Attribute("SubsidioCausado")?.Value ?? "0");
                    }
                }
            }
        }

        return result;
    }
}
