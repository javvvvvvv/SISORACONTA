using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using System;

namespace SistemaContable.Api.Hubs;

public class ColaboracionHub : Hub
{
    public async Task EnviarMensajeChat(string canal, string usuario, string mensaje)
    {
        await Clients.Group(canal).SendAsync("NuevoMensajeChat", new 
        { 
            Id = Guid.NewGuid(),
            Canal = canal,
            AutorId = usuario, 
            Contenido = mensaje, 
            FechaEnvio = DateTime.UtcNow 
        });
    }

    public async Task UnirseACanal(string canal)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, canal);
    }

    public async Task SalirDeCanal(string canal)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, canal);
    }
}
