using Microsoft.EntityFrameworkCore;

namespace Employee.Application.Interface
{
    public interface IDomainEventDispatcher
    {
        public Task DispatchAsync(DbContext context);
    }
}
