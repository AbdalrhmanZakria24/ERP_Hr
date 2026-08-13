using Microsoft.EntityFrameworkCore;

namespace TenantServisce.Infrastructure.Service
{
    public class DomainEventDispatcher : IDomainEventDispatcher
    {
        private readonly IMediator _mediator;

        public DomainEventDispatcher(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task DispatchAsync(DbContext context)
        {
            var entities = context.ChangeTracker
                .Entries<BaseEntity>()
                .Where(c => c.Entity.domainEvents.Any())
                .Select(c => c.Entity)
                .ToList();

            var domainEvents = entities
                .SelectMany(x => x.domainEvents)
                .ToList();

            foreach (var entity in entities)
                entity.ClearDomainEvents();

            foreach(var entity in domainEvents)
                await  _mediator.Publish(entity);
        }
    }
}
