namespace Leave.Application.Interfaces
{
    public interface ICurrentUser
    {
        public string UserId { get; }
        public Guid TenantId { get; }
    }
}
