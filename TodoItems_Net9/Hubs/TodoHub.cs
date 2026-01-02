using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace TodoItems_Net9.Hubs
{
    public class TodoHub : Hub
    {
        // Denne metode sender en meddelelse til alle klienter
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
