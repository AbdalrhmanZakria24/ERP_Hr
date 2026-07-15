namespace Employee.Application.Interface
{
    public interface ICurrentUserService
    {
        public Guid TenantId { get; }
        public string UserId { get; }
    }
}
    