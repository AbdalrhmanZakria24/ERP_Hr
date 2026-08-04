using Microsoft.AspNetCore.SignalR;
using Notification.API.Hubs;

namespace Notification.Infrastructure.Servics
{
    public class NotificationSender : INotificationSender
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationSender(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }
        public async Task SendAsync(Guid receiverId, object notification)
        {
            await _hubContext
            .Clients
            .User(receiverId.ToString())
            .SendAsync("ReceiveNotification", notification);
        }
    }
}
