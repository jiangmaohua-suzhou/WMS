using Microsoft.AspNetCore.SignalR;
using WMS.Application.Interfaces;

namespace WMS.Hubs;

public class WmsHub : Hub
{
    public async Task JoinWarehouseGroup(long warehouseId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"warehouse-{warehouseId}");
    }
}

public class SignalRNotificationService(IHubContext<WmsHub> hubContext) : INotificationService
{
    public async Task SendToAllAsync(string eventType, object payload, CancellationToken cancellationToken = default)
    {
        await hubContext.Clients.All.SendAsync(eventType, payload, cancellationToken);
    }
}
