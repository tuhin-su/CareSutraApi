using BabyQueen.Infrastructure;
using Microsoft.AspNetCore.SignalR;

namespace BabyQueen.Router
{
    /// <summary>
    /// An example of a PUBLIC WebSocket hub using the Standard Messaging System.
    /// Clients call 'Call' with { cmd, argsv }.
    /// </summary>
    [Path("/chat/public")]
    public class PublicChatHub : WsHandler
    {
        public async Task<string> SendAnnouncement(string message)
        {
            var username = Context.User?.Identity?.Name ?? "Guest";
            
            // Broadcast to all clients (traditional way)
            await Clients.All.SendAsync("ReceivePublicMessage", username, message);
            
            Console.WriteLine($"[PublicChat] {username}: {message}");

            // Return some data to be wrapped in WsResponse.Data
            return $"Announcement delivered as {username}";
        }

        public override async Task OnConnectedAsync()
        {
            await Clients.All.SendAsync("ReceivePublicMessage", "System", "A new guest has joined the public chat.");
            await base.OnConnectedAsync();
        }
    }
}
