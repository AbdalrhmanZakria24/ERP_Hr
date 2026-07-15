using TenantServisce.Infrastructure.Persistence;

namespace TenantServisce.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TanantDbContext _dbContext;

        public UnitOfWork(TanantDbContext dbContext,
            IReposatory<Tenant> TenantReposatory,
            IReposatory<TenantSettings> TenantSettingsreposatory)
        {
            _dbContext = dbContext;
            this.TenantReposatory = TenantReposatory;
            this.TenantSettingsreposatory = TenantSettingsreposatory;
        }

        public IReposatory<Tenant> TenantReposatory { get; }
        public IReposatory<TenantSettings> TenantSettingsreposatory { get; }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public async Task Commitasync()
            =>await _dbContext.SaveChangesAsync();
    }
}
