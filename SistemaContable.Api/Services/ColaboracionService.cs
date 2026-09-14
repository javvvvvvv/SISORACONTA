using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SistemaContable.Api.Data;
using SistemaContable.Api.Hubs;
using SistemaContable.Domain.Entities;
using SistemaContable.Domain.Enums;

namespace SistemaContable.Api.Services;

public class ColaboracionService
{
    private readonly AppDbContext _db;
    private readonly IHubContext<ColaboracionHub> _hub;

    public ColaboracionService(AppDbContext db, IHubContext<ColaboracionHub> hub)
    {
        _db = db;
        _hub = hub;
    }

    public async Task<List<ComentarioContextual>> ObtenerComentariosAsync(string destinoTipo, Guid destinoId)
    {
        return await _db.Comentarios
            .Where(c => c.DestinoTipo == destinoTipo && c.DestinoId == destinoId)
            .OrderBy(c => c.FechaCreacion)
            .ToListAsync();
    }

    public async Task<ComentarioContextual> AgregarComentarioAsync(string rfc, string destinoTipo, Guid destinoId, string contenido, string autorId)
    {
        var comentario = new ComentarioContextual
        {
            EntidadRfc = rfc,
            DestinoTipo = destinoTipo,
            DestinoId = destinoId,
            Contenido = contenido,
            AutorId = autorId
        };
        _db.Comentarios.Add(comentario);
        await _db.SaveChangesAsync();

        // Notificar en tiempo real a los interesados en este destinoId
        await _hub.Clients.Group(destinoId.ToString()).SendAsync("NuevoComentario", comentario);

        return comentario;
    }

    public async Task ResolverComentarioAsync(Guid id)
    {
        var comentario = await _db.Comentarios.FindAsync(id);
        if (comentario != null)
        {
            comentario.Estado = EstadoComentario.Resuelto;
            await _db.SaveChangesAsync();
            await _hub.Clients.Group(comentario.DestinoId.ToString()).SendAsync("ComentarioResuelto", id);
        }
    }
}

public class ComentarioRequest 
{ 
    public string Contenido { get; set; } = ""; 
    public string AutorId { get; set; } = ""; 
}
