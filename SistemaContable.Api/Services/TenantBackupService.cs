using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;
using System.Collections.Generic;

namespace SistemaContable.Api.Services;

public class TenantBackupData
{
    public string TenantRfc { get; set; } = string.Empty;
    public DateTime FechaRespaldo { get; set; }
    public List<CatCuenta> Cuentas { get; set; } = new();
    public List<Poliza> Polizas { get; set; } = new();
}

public class TenantBackupService
{
    private readonly AppDbContext _context;
    // En producción se inyectaría mediante IOptions
    private readonly byte[] _masterKey = new byte[32] { 1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32 }; 

    public TenantBackupService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(byte[] FileBytes, string Sha256Hash)> GenerarRespaldoAsync(string tenantRfc)
    {
        // 1. Extraer datos del Tenant (usando IgnoreQueryFilters si es necesario o simplemente el filtro normal asumiendo que ya está aplicado, pero aquí lo haremos manual para asegurar la integridad total del respaldo)
        var backupData = new TenantBackupData
        {
            TenantRfc = tenantRfc,
            FechaRespaldo = DateTime.UtcNow,
            Cuentas = await _context.CatCuentas.IgnoreQueryFilters().Where(c => c.EntidadRfc == tenantRfc).AsNoTracking().ToListAsync(),
            Polizas = await _context.Polizas.IgnoreQueryFilters().Include(p => p.Detalles).Where(p => p.EntidadRfc == tenantRfc).AsNoTracking().ToListAsync()
        };

        // 2. Serializar a JSON
        var options = new JsonSerializerOptions { ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve };
        var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(backupData, options);

        // 3. Comprimir (GZip)
        using var memoryStream = new MemoryStream();
        using (var gzipStream = new GZipStream(memoryStream, CompressionLevel.Optimal, true))
        {
            await gzipStream.WriteAsync(jsonBytes, 0, jsonBytes.Length);
        }
        var compressedBytes = memoryStream.ToArray();

        // 4. Cifrado AES-256-GCM
        var nonce = new byte[12];
        RandomNumberGenerator.Fill(nonce);
        var tag = new byte[16];
        var cipherText = new byte[compressedBytes.Length];

        using (var aesGcm = new AesGcm(_masterKey, 16))
        {
            aesGcm.Encrypt(nonce, compressedBytes, cipherText, tag);
        }

        // Estructura del archivo: [Nonce 12 bytes] [Tag 16 bytes] [CipherText N bytes]
        var finalFileBytes = new byte[nonce.Length + tag.Length + cipherText.Length];
        Buffer.BlockCopy(nonce, 0, finalFileBytes, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, finalFileBytes, nonce.Length, tag.Length);
        Buffer.BlockCopy(cipherText, 0, finalFileBytes, nonce.Length + tag.Length, cipherText.Length);

        // 5. Calcular Hash SHA-256 del archivo cifrado
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(finalFileBytes);
        var hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();

        return (finalFileBytes, hashString);
    }
}
