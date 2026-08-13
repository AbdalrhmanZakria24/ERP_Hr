namespace Attendance.Infrastructure.Events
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
                            .Where(x => x.Entity.domainEvents.Any())
                            .Select(x => x.Entity)
                            .ToList();

            var domainEvent = entities
                .SelectMany(x => x.domainEvents)
                .ToList();

            foreach (var entity in entities)
                entity.ClearDomainEvents();

            foreach(var entity in domainEvent)
                await _mediator.Publish(entity);
        }
    }
}
