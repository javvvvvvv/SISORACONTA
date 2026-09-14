using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SistemaContable.Api.Services;

public class SatXmlSignerService
{
    private readonly CertificadoSelloDigitalService _csdService;

    public SatXmlSignerService(CertificadoSelloDigitalService csdService)
    {
        _csdService = csdService;
    }

    public async Task<string> SellarXmlAnexo24Async(string xmlContent)
    {
        var csd = await _csdService.ObtenerCsdActivoAsync();
        if (csd == null)
            throw new InvalidOperationException("No se encontró un CSD activo para la empresa actual. Cargue su certificado primero.");

        if (DateTime.UtcNow < csd.FechaInicio || DateTime.UtcNow > csd.FechaFin)
            throw new InvalidOperationException("El CSD actual se encuentra expirado o aún no es válido.");

        // 1. Generate Cadena Original (Simulated for this implementation if we don't have the SAT XSLT)
        // A real implementation would use XslCompiledTransform with SAT's rules.
        string cadenaOriginal = GenerarCadenaOriginal(xmlContent);

        // 2. Sign the Cadena Original
        var cadenaBytes = Encoding.UTF8.GetBytes(cadenaOriginal);
        byte[] signature;

        using (var rsa = RSA.Create())
        {
            var passwordBytes = Encoding.UTF8.GetBytes(csd.KeyPasswordEncrypted);
            rsa.ImportEncryptedPkcs8PrivateKey(passwordBytes, csd.KeyBytes, out _);

            signature = rsa.SignData(cadenaBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }

        string selloBase64 = Convert.ToBase64String(signature);
        string certBase64 = Convert.ToBase64String(csd.CerBytes);

        // 3. Embed in XML
        var doc = XDocument.Parse(xmlContent);
        var root = doc.Root;
        if (root != null)
        {
            root.SetAttributeValue("sello", selloBase64);
            root.SetAttributeValue("noCertificado", csd.NumeroSerie);
            root.SetAttributeValue("certificado", certBase64);
        }

        return doc.ToString();
    }

    private string GenerarCadenaOriginal(string xmlContent)
    {
        // En una implementación real:
        // var xslt = new XslCompiledTransform();
        // xslt.Load("http://www.sat.gob.mx/esquemas/ContabilidadE/1_3/PolizasPeriodo/PolizasPeriodo_1_2.xslt");
        // xslt.Transform(...);
        
        // Simulación para Anexo 24: (Versión|RFC|Mes|Anio|TipoSolicitud|NumOrden|NumTramite)
        var doc = XDocument.Parse(xmlContent);
        var root = doc.Root;
        if (root == null) return "||1.3|MOCK_CADENA_ORIGINAL||";

        var sb = new StringBuilder();
        sb.Append("||");
        sb.Append(root.Attribute("Version")?.Value ?? "1.3").Append("|");
        sb.Append(root.Attribute("RFC")?.Value ?? string.Empty).Append("|");
        sb.Append(root.Attribute("Mes")?.Value ?? string.Empty).Append("|");
        sb.Append(root.Attribute("Anio")?.Value ?? string.Empty).Append("|");
        sb.Append(root.Attribute("TipoSolicitud")?.Value ?? string.Empty).Append("|");
        sb.Append(root.Attribute("NumOrden")?.Value ?? string.Empty).Append("|");
        sb.Append(root.Attribute("NumTramite")?.Value ?? string.Empty).Append("||");
        return sb.ToString();
    }
}
