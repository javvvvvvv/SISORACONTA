using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Api.Services;
using SistemaContable.Domain.Entities;
using Xunit;

namespace SistemaContable.Tests.Services;

public class TenantRestoreServiceTests
{
    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        return new AppDbContext(options, new SistemaContable.Infrastructure.Interceptors.InmutabilidadPolizaInterceptor());
    }

    [Fact]
    public async Task RestaurarRespaldoAsync_CorruptedHash_ThrowsException()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var restoreService = new TenantRestoreService(context);

        byte[] fakeBackup = new byte[100]; // Random fake backup
        RandomNumberGenerator.Fill(fakeBackup);
        
        // This hash won't match the random bytes
        string expectedHash = "a4b5c6"; 

        // Act & Assert
        var ex = await Assert.ThrowsAsync<Exception>(() => 
            restoreService.RestaurarRespaldoAsync("RFC-TEST", fakeBackup, expectedHash));

        Assert.Contains("El archivo de respaldo está corrupto o fue modificado", ex.Message);
    }
}
