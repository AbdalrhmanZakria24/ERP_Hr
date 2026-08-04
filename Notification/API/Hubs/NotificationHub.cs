using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Notification.API.Hubs
{
    [Authorize]
    public class NotificationHub :Hub
    {
        public override async Task OnConnectedAsync()
        {
            Console.WriteLine($"User Connected : {Context.UserIdentifier}");

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            Console.WriteLine($"User Disconnected : {Context.UserIdentifier}");

            await base.OnDisconnectedAsync(exception);
        }
    }
}
