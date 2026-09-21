using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SistemaContable.Api.Data;
using SistemaContable.Domain.Entities;

namespace SistemaContable.Api.Hubs;

public class ContableHub : Hub
{
    private readonly AppDbContext _db;

    public ContableHub(AppDbContext db)
    {
        _db = db;
    }

    public async Task EnviarMensajeChat(string receptorId, string contenido)
    {
        var emisorId = Context.UserIdentifier ?? "TestUser"; // In production, grab from JWT
        var tenant = _db.CurrentTenantId;
        if (string.IsNullOrEmpty(tenant)) tenant = "AAA010101AAA"; // fallback

        var msg = new MensajeChatInterno
        {
            EntidadRfc = tenant,
            AutorId = emisorId,
            ReceptorId = receptorId,
            Contenido = contenido,
            FechaEnvio = DateTime.UtcNow,
            Leido = false
        };

        _db.MensajesChat.Add(msg);
        await _db.SaveChangesAsync();

        // Send back to sender
        await Clients.Caller.SendAsync("RecibirMensajeChat", msg);

        // Send to receiver if connected (in a real app we'd map users to connection IDs)
        // Here we broadcast to everyone for the demo, but we should target by UserId
        await Clients.User(receptorId).SendAsync("RecibirMensajeChat", msg);
        // Fallback demo broadbast
        await Clients.All.SendAsync("RecibirMensajeChat", msg);
    }
}
