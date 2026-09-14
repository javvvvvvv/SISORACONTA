using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Api.Services;
using Xunit;

namespace SistemaContable.Tests;

public class SatXmlSignerTests
{
    private (byte[] cerBytes, byte[] keyBytes, string password) GenerarCertificadoPrueba()
    {
        // Genera un par de llaves RSA 2048
        using var rsa = RSA.Create(2048);
        var request = new CertificateRequest("CN=TEST, OID.2.5.4.45=AAA010101AAA", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        
        var cert = request.CreateSelfSigned(DateTimeOffset.Now, DateTimeOffset.Now.AddYears(1));
        var cerBytes = cert.Export(X509ContentType.Cert);
        
        var password = "password123";
        var keyBytes = rsa.ExportEncryptedPkcs8PrivateKey(password, new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 100000));
        
        return (cerBytes, keyBytes, password);
    }

    [Fact]
    public async Task SellarXmlAnexo24_GeneraFirmaValida_Y_PuedeSerVerificadaConLlavePublica()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var mockTenant = new MockTenantProvider("AAA010101AAA");
        var dbContext = new AppDbContext(options, null!, mockTenant);
        
        var csdService = new CertificadoSelloDigitalService(dbContext, mockTenant);
        var signerService = new SatXmlSignerService(csdService);

        var (cerBytes, keyBytes, password) = GenerarCertificadoPrueba();
        await csdService.CargarCsdAsync(cerBytes, keyBytes, password);

        string xmlOriginal = "<PolizasPeriodo Version=\"1.3\" RFC=\"AAA010101AAA\" Mes=\"01\" Anio=\"2026\" TipoSolicitud=\"AF\" NumOrden=\"ABC1234567/10\" NumTramite=\"\"></PolizasPeriodo>";

        // Act
        string xmlSellado = await signerService.SellarXmlAnexo24Async(xmlOriginal);

        // Assert
        var doc = XDocument.Parse(xmlSellado);
        var root = doc.Root;
        Assert.NotNull(root);
        
        string selloBase64 = root.Attribute("sello")?.Value ?? string.Empty;
        string certBase64 = root.Attribute("certificado")?.Value ?? string.Empty;
        
        Assert.NotEmpty(selloBase64);
        Assert.NotEmpty(certBase64);

        // Extract public key and verify
        byte[] certBytes = Convert.FromBase64String(certBase64);
        using var x509 = new X509Certificate2(certBytes);
        using var rsaPublic = x509.GetRSAPublicKey();
        Assert.NotNull(rsaPublic);

        string cadenaOriginal = "||1.3|AAA010101AAA|01|2026|AF|ABC1234567/10|||";
        byte[] cadenaBytes = Encoding.UTF8.GetBytes(cadenaOriginal);
        byte[] firmaBytes = Convert.FromBase64String(selloBase64);

        bool esFirmaValida = rsaPublic.VerifyData(cadenaBytes, firmaBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        Assert.True(esFirmaValida, "La firma criptográfica no coincide matemáticamente con el XML generado y la llave pública.");
    }
    
    private class MockTenantProvider : ITenantProvider
    {
        public string TenantId { get; private set; }
        public MockTenantProvider(string id) => TenantId = id;
        public void SetTenantId(string id) => TenantId = id;
    }
}
