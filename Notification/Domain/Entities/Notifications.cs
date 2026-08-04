namespace Notification.Domain.Entities
{
    public class Notifications :AuditableEntity
    {
        public Guid ReceiverId { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string Message { get; private set; } = string.Empty;

        public NotificationType Type { get; private set; }

        public NotificationChannel Channel { get; private set; }

        public NotificationStatus Status { get; private set; } = NotificationStatus.Pending;

        public bool IsRead { get; private set; } = false;
        public DateTime? SentAt { get; private set; } = null;

        public DateTime? ReadAt { get; private set; } = null;
        public int RetryCount { get; private set; }
        public Guid? ReferenceId { get; private set; }

        public Guid TenantId { get; private set; }

        protected Notifications()
        {  
        }

        public Notifications(Guid receiverId, string title, string message, 
            NotificationType type, NotificationChannel channel, Guid tenantId)
        {
            ReceiverId = receiverId;
            Title = title;
            Message = message;
            Type = type;
            Channel = channel;
            TenantId = tenantId;
        }

        public void Update(string? title, string? message,
            NotificationType? type, NotificationChannel? channel)
        {
            if (!string.IsNullOrWhiteSpace(title))
                Title = title;

            if (!string.IsNullOrWhiteSpace(message))
                Message = message;

            if (type.HasValue)
                Type = type.Value;

            if (channel.HasValue)
                Channel = channel.Value;
        }

        public void MarkAsRead()
        {
            IsRead = true;
            ReadAt = DateTime.UtcNow;
        }
        public void MarkAsSent()
        {
            Status = NotificationStatus.Sent;
            SentAt = DateTime.UtcNow;
        }
        public void MarkAsFailed()
        {
            Status = NotificationStatus.Failed;
        }

        public void IncreaseRetry()
        {
            RetryCount++;
        }
        public void RetryFailed()
        {
            RetryCount++;
            Status = NotificationStatus.Pending;
        }

        public void SetReference(Guid referenceId)
        {
            ReferenceId = referenceId;
        }
    }
}
