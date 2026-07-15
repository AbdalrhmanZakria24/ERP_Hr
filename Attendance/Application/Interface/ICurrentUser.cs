namespace Attendance.Application.Interface
{
    public interface ICurrentUser
    {
        public Guid TenantId { get; }
        public string UserId { get; }
    }
}
