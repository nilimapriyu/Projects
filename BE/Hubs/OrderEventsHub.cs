using Microsoft.AspNetCore.SignalR;

namespace BE.Hubs;

/// <summary>
/// SignalR Hub for real-time Kafka event streaming to connected browser clients.
/// Clients connect to this hub and receive live order events as Kafka consumes them.
/// Multiple browser tabs (different roles) all receive the same broadcast simultaneously.
/// </summary>
public class OrderEventsHub : Hub
{
    // Client method names - these match what Angular listens for
    public const string ReceiveOrderEvent = "ReceiveOrderEvent";
    public const string ReceiveConnectionStatus = "ReceiveConnectionStatus";

    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync(ReceiveConnectionStatus, new
        {
            Status = "Connected",
            Message = "Successfully connected to Zwigy Order Events stream",
            Timestamp = DateTime.UtcNow
        });
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
