namespace Notification.Application.Interfaces
{
    public interface ICurrentUser
    {
        public Guid TenantId { get;}
        public string UserId { get;}
    }
}
