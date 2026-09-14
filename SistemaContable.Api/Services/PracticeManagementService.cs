using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Api.Services;

public class RentabilidadClienteDto
{
    public string EntidadRfc { get; set; } = string.Empty;
    public decimal HonorarioMensual { get; set; } = 15000m; // Default dummy
    public int MinutosTotalesInvertidos { get; set; }
    public decimal CostoHoraHombre { get; set; } = 500m; // $500 MXN / hr
    public decimal CostoTotal { get; set; }
    public decimal MargenRentabilidad { get; set; }
}

public class PracticeManagementService
{
    private readonly AppDbContext _db;

    public PracticeManagementService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<RentabilidadClienteDto>> ObtenerRentabilidadClientesAsync(int mes, int ejercicio)
    {
        var timesheets = await _db.Timesheets
            .Where(t => t.Fecha.Month == mes && t.Fecha.Year == ejercicio)
            .GroupBy(t => t.EntidadRfc)
            .Select(g => new 
            {
                Rfc = g.Key,
                MinutosTotales = g.Sum(x => x.MinutosInvertidos)
            })
            .ToListAsync();

        var result = new List<RentabilidadClienteDto>();

        foreach (var ts in timesheets)
        {
            var dto = new RentabilidadClienteDto
            {
                EntidadRfc = ts.Rfc,
                MinutosTotalesInvertidos = ts.MinutosTotales,
            };
            dto.CostoTotal = Math.Round((ts.MinutosTotales / 60m) * dto.CostoHoraHombre, 2);
            dto.MargenRentabilidad = dto.HonorarioMensual - dto.CostoTotal;
            result.Add(dto);
        }

        return result;
    }

    public async Task<DocumentoCliente> SubirDocumentoClienteAsync(string rfc, IFormFile file, string tipoDocumento)
    {
        if (file == null || file.Length == 0) throw new Exception("Archivo inválido");

        var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads", rfc);
        if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

        var filePath = Path.Combine(uploadDir, file.FileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var doc = new DocumentoCliente
        {
            EntidadRfc = rfc,
            NombreArchivo = file.FileName,
            RutaAlmacenamiento = filePath,
            TipoDocumento = tipoDocumento
        };

        _db.DocumentosClientes.Add(doc);
        await _db.SaveChangesAsync();

        return doc;
    }

    public async Task<List<DocumentoCliente>> ListarDocumentosClienteAsync(string rfc)
    {
        return await _db.DocumentosClientes
            .Where(d => d.EntidadRfc == rfc)
            .OrderByDescending(d => d.FechaSubida)
            .ToListAsync();
    }
}
