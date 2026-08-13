using Microsoft.EntityFrameworkCore;

namespace TenantServisce.Application.Interfaces
{
    public interface IDomainEventDispatcher
    {
        public Task DispatchAsync(DbContext context);
    }
}
