using Microsoft.AspNetCore.SignalR;

namespace POS.Web.Realtime;

public sealed class PosSyncHub : Hub
{
}

public sealed class PosLiveSyncService(IHubContext<PosSyncHub> hub)
{
    public event Func<Task>? DeliveryChanged;
    public event Func<Task>? TablesChanged;

    public async Task NotifyDeliveryChangedAsync()
    {
        var handlers = DeliveryChanged;
        if (handlers is not null)
        {
            foreach (Func<Task> handler in handlers.GetInvocationList())
            {
                try { await handler(); } catch { /* ignore closed circuit */ }
            }
        }

        await hub.Clients.All.SendAsync("DeliveryUpdated");
    }

    public async Task NotifyTablesChangedAsync()
    {
        var handlers = TablesChanged;
        if (handlers is not null)
        {
            foreach (Func<Task> handler in handlers.GetInvocationList())
            {
                try { await handler(); } catch { /* ignore closed circuit */ }
            }
        }

        await hub.Clients.All.SendAsync("TablesUpdated");
    }
}
