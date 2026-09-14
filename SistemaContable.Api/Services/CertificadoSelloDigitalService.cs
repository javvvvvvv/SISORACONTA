using System;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;

namespace SistemaContable.Api.Services;

public class CertificadoSelloDigitalService
{
    private readonly AppDbContext _db;
    private readonly ITenantProvider _tenant;

    public CertificadoSelloDigitalService(AppDbContext db, ITenantProvider tenant)
    {
        _db = db;
        _tenant = tenant;
    }

    public async Task<TenantCsd> CargarCsdAsync(byte[] cerBytes, byte[] keyBytes, string password)
    {
        // 1. Read Certificate
        using var x509 = new X509Certificate2(cerBytes);
        
        // SAT certs usually contain RFC in OID.2.5.4.45
        string rfc = ExtraerRfc(x509.Subject);
        if (string.IsNullOrEmpty(rfc))
        {
            // fallback: might be in the CN or other field, assuming tenant's RFC if not found
            rfc = _tenant.TenantId;
        }
        string numeroSerie = GetSerialNumberString(x509.GetSerialNumber());

        // 2. Validate Private Key
        using var rsa = RSA.Create();
        var passwordBytes = Encoding.UTF8.GetBytes(password);
        try
        {
            rsa.ImportEncryptedPkcs8PrivateKey(passwordBytes, keyBytes, out _);
        }
        catch (CryptographicException)
        {
            throw new InvalidOperationException("La contraseña es incorrecta o la llave privada no tiene el formato esperado (PKCS#8).");
        }

        // 3. Save to DB
        var csd = await _db.TenantCsds.FirstOrDefaultAsync(c => c.EntidadRfc == _tenant.TenantId);
        if (csd == null)
        {
            csd = new TenantCsd { EntidadRfc = _tenant.TenantId };
            _db.TenantCsds.Add(csd);
        }

        csd.NumeroSerie = GetSerialNumberString(x509.GetSerialNumber());
        csd.FechaInicio = x509.NotBefore;
        csd.FechaFin = x509.NotAfter;
        csd.CerBytes = cerBytes;
        csd.KeyBytes = keyBytes;
        csd.KeyPasswordEncrypted = password; // In production this should be encrypted
        csd.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync();

        return csd;
    }

    public async Task<TenantCsd?> ObtenerCsdActivoAsync()
    {
        return await _db.TenantCsds.FirstOrDefaultAsync(c => c.EntidadRfc == _tenant.TenantId);
    }

    public bool ValidarLlavePrivada(byte[] keyBytes, string password)
    {
        try
        {
            using var rsa = RSA.Create();
            rsa.ImportEncryptedPkcs8PrivateKey(Encoding.UTF8.GetBytes(password), keyBytes, out _);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private string ExtraerRfc(string subject)
    {
        // Example: OID.2.5.4.45=AAA010101AAA, OID.2.5.4.5=...
        var parts = subject.Split(',').Select(p => p.Trim());
        var rfcPart = parts.FirstOrDefault(p => p.StartsWith("OID.2.5.4.45=") || p.StartsWith("2.5.4.45="));
        if (rfcPart != null)
        {
            return rfcPart.Split('=')[1].Trim();
        }
        
        var cnPart = parts.FirstOrDefault(p => p.StartsWith("CN="));
        if (cnPart != null && cnPart.Length > 12)
        {
            // Fallback strategy if needed
        }
        
        return string.Empty;
    }

    private string GetSerialNumberString(byte[] serial)
    {
        // For SAT, we can just use ToHexString or sanitize for XML.
        // If we strictly need the SAT ASCII decoding:
        var hex = Convert.ToHexString(serial.Reverse().ToArray());
        return hex;
    }
}
