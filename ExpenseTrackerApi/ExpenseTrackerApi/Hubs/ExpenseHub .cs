using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace ExpenseTrackerApi.Hubs
{
    public class ExpenseHub : Hub
    {
        // UserId -> multiple ConnectionIds
        private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> Connections = new();

        // =========================================================
        // 1. CONNECTION LIFECYCLE
        // =========================================================

        public override async Task OnConnectedAsync()
        {
            string connectionId = Context.ConnectionId;

            string? userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId != null)
            {
                var userConnections = Connections.GetOrAdd(userId, _ => new ConcurrentDictionary<string, byte>());

                userConnections.TryAdd(connectionId, 0);
            }

            Console.WriteLine($"Connected: {connectionId}, User: {userId}");

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            string connectionId = Context.ConnectionId;

            string? userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId != null && Connections.TryGetValue(userId, out var userConnections))
            {
                userConnections.TryRemove(connectionId, out _);

                if (userConnections.IsEmpty)
                {
                    Connections.TryRemove(userId, out _);
                }
            }

            Console.WriteLine($"Disconnected: {connectionId}, User: {userId}");

            await base.OnDisconnectedAsync(exception);
        }


        // =========================================================
        // 2. SEND TO CURRENT CALLER
        // =========================================================

        public async Task SendToCaller(string message)
        {
            await Clients.Caller.SendAsync("ReceiveCallerMessage", message);
        }


        // =========================================================
        // 3. SEND TO SPECIFIC CONNECTION
        // =========================================================

        public async Task SendToConnection(string connectionId, string message)
        {
            await Clients.Client(connectionId).SendAsync("ReceiveConnectionMessage", message);
        }


        // =========================================================
        // 4. SEND TO ALL CLIENTS
        // =========================================================

        public async Task SendToAll(string message)
        {
            await Clients.All.SendAsync("ReceiveAllMessage", message);
        }


        // =========================================================
        // 5. SEND TO CURRENT USER
        // =========================================================

        public async Task SendToMyself(string message)
        {
            string? userId = Context.UserIdentifier;

            if (string.IsNullOrEmpty(userId))
            {
                throw new HubException("User is not authenticated.");
            }

            await Clients.User(userId).SendAsync("ReceiveUserMessage", message);
        }


        // =========================================================
        // 6. SEND TO SPECIFIC USER
        // =========================================================

        public async Task SendToUser(string targetUserId, string message)
        {
            await Clients.User(targetUserId).SendAsync("ReceiveUserMessage", message);
        }


        // =========================================================
        // 7. JOIN GROUP
        // =========================================================

        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

            await Clients.Caller.SendAsync("GroupJoined", groupName);
        }


        // =========================================================
        // 8. LEAVE GROUP
        // =========================================================

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                groupName);

            await Clients.Caller.SendAsync(
                "GroupLeft",
                groupName);
        }


        // =========================================================
        // 9. SEND TO GROUP
        // =========================================================

        public async Task SendToGroup(
            string groupName,
            string message)
        {
            await Clients.Group(groupName)
                .SendAsync(
                    "ReceiveGroupMessage",
                    message);
        }


        // =========================================================
        // 10. GET CURRENT CONNECTION INFORMATION
        // =========================================================

        public Task<object> GetConnectionInfo()
        {
            return Task.FromResult<object>(new
            {
                ConnectionId = Context.ConnectionId,
                UserId = Context.UserIdentifier,
                UserName = Context.User?.Identity?.Name
            });
        }


        // =========================================================
        // 11. RETURN DATA DIRECTLY TO CALLER
        // =========================================================

        public Task<string> GetData()
        {
            return Task.FromResult($"Hello from server. ConnectionId: {Context.ConnectionId}");
        }
    }
}