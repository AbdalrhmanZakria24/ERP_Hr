namespace TenantServisce.Application.Interfaces.UnitOfWork
{
    public interface IUnitOfWork
    {
        public IReposatory<Tenant> TenantReposatory { get; }
        public IReposatory<TenantSettings> TenantSettingsreposatory { get; }
        public  Task Commitasync();
        public void Dispose();
    }
}
