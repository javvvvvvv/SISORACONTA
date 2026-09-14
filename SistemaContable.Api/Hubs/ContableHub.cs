using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace SistemaContable.Api.Hubs;

// We allow anonymous for simplicity in this demo, but typically [Authorize]
public class ContableHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        // Could group by Tenant using the HTTP Context / User claims
        await base.OnConnectedAsync();
    }
}
