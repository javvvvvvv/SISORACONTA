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

namespace SistemaContable.Api.Services;

public class TenantRestoreService
{
    private readonly AppDbContext _context;
    private readonly byte[] _masterKey = new byte[32] { 1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32 }; 

    public TenantRestoreService(AppDbContext context)
    {
        _context = context;
    }

    public async Task RestaurarRespaldoAsync(string tenantRfc, byte[] backupFile, string expectedSha256)
    {
        // 1. Validar Hash SHA-256 (Integridad Básica)
        using var sha256 = SHA256.Create();
        var actualHash = BitConverter.ToString(sha256.ComputeHash(backupFile)).Replace("-", "").ToLowerInvariant();
        
        if (actualHash != expectedSha256.ToLowerInvariant())
        {
            throw new Exception("El archivo de respaldo está corrupto o fue modificado (Hash mismatch).");
        }

        // 2. Extraer componentes del cifrado (Nonce, Tag, CipherText)
        if (backupFile.Length < 12 + 16)
        {
            throw new Exception("Archivo inválido o tamaño incorrecto.");
        }

        var nonce = new byte[12];
        var tag = new byte[16];
        var cipherText = new byte[backupFile.Length - 12 - 16];

        Buffer.BlockCopy(backupFile, 0, nonce, 0, nonce.Length);
        Buffer.BlockCopy(backupFile, nonce.Length, tag, 0, tag.Length);
        Buffer.BlockCopy(backupFile, nonce.Length + tag.Length, cipherText, 0, cipherText.Length);

        // 3. Descifrar AES-256-GCM
        var compressedBytes = new byte[cipherText.Length];
        try
        {
            using (var aesGcm = new AesGcm(_masterKey, 16))
            {
                aesGcm.Decrypt(nonce, cipherText, tag, compressedBytes);
            }
        }
        catch (CryptographicException)
        {
            throw new Exception("Error de descifrado: Llave incorrecta o archivo manipulado.");
        }

        // 4. Descomprimir (GZip)
        byte[] jsonBytes;
        using (var memoryStream = new MemoryStream(compressedBytes))
        using (var gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress))
        using (var outputStream = new MemoryStream())
        {
            await gzipStream.CopyToAsync(outputStream);
            jsonBytes = outputStream.ToArray();
        }

        // 5. Deserializar
        var backupData = JsonSerializer.Deserialize<TenantBackupData>(jsonBytes, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
        if (backupData == null || backupData.TenantRfc != tenantRfc)
        {
            throw new Exception($"El respaldo pertenece a otra empresa ({backupData?.TenantRfc}) o es inválido.");
        }

        // 6. Ejecutar Restauración en Transacción (Rollback en caso de error)
        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            // Borrar datos actuales del tenant
            await _context.Polizas.IgnoreQueryFilters().Where(p => p.EntidadRfc == tenantRfc).ExecuteDeleteAsync();
            await _context.CatCuentas.IgnoreQueryFilters().Where(c => c.EntidadRfc == tenantRfc).ExecuteDeleteAsync();
            
            // Inyectar datos del respaldo
            if (backupData.Cuentas != null && backupData.Cuentas.Any())
            {
                await _context.CatCuentas.AddRangeAsync(backupData.Cuentas);
            }
            if (backupData.Polizas != null && backupData.Polizas.Any())
            {
                await _context.Polizas.AddRangeAsync(backupData.Polizas);
            }

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            throw new Exception("Error durante la restauración. Todos los cambios han sido revertidos de manera segura (Rollback).");
        }
    }
}
