using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.AspNetCore.SignalR;

namespace BabyQueen.Router
{
    [Path("/chat")]
    [UseMiddleware(typeof(AuthGuard))]
    public class ChatHub : WsHandler
    {
        public async Task<bool> BroadcastMessage(string message)
        {
            var username = Context.User?.Identity?.Name ?? "Anonymous";
            await Clients.All.SendAsync("ReceiveMessage", username, message);
            
            return true; // Success response
        }

        public override async Task OnConnectedAsync()
        {
            var username = Context.User?.Identity?.Name ?? "Anonymous";
            await Clients.All.SendAsync("ReceiveMessage", "System", $"{username} joined the chat.");
            await base.OnConnectedAsync();
        }
    }
}
