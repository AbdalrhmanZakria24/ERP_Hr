namespace Notification.Application.CQRS.Command.NotificationCommand.CreateNotification
{
    public sealed record CreateNotificationCommand(Guid receiverId,
        string title,
        string message,
        NotificationType type,
        NotificationChannel channel,
        Guid? referenceId,
        Guid tenantId) : IRequest<ResultT<Guid>>;
}
