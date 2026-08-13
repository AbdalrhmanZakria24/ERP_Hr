using TenantServisce.Infrastructure.Persistence;

namespace TenantServisce.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TanantDbContext _dbContext;
        private readonly IDomainEventDispatcher _eventDispatcher;

        public UnitOfWork(TanantDbContext dbContext,
            IReposatory<Tenant> TenantReposatory,
            IReposatory<TenantSettings> TenantSettingsreposatory,
            IDomainEventDispatcher eventDispatcher)
        {
            _dbContext = dbContext;
            this.TenantReposatory = TenantReposatory;
            this.TenantSettingsreposatory = TenantSettingsreposatory;
            _eventDispatcher = eventDispatcher;
        }

        public IReposatory<Tenant> TenantReposatory { get; }
        public IReposatory<TenantSettings> TenantSettingsreposatory { get; }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public async Task Commitasync()
        {
            await _dbContext.SaveChangesAsync();
            await _eventDispatcher.DispatchAsync(_dbContext);
        }
    }
}
