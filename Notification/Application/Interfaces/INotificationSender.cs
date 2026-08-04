namespace Notification.Application.Interfaces
{
    public interface INotificationSender
    {
        Task SendAsync(Guid receiverId,
        object notification);
    }
}
