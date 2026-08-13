
using BuildingBlocks.Messaging.Abstractions;
using BuildingBlocks.Messaging.Contracts.Employee.Tenant;

namespace TenantServisce.Application.IntegrationEvents
{
    public class TenantDomainEventHandler : INotificationHandler<TenantDomainEvent>
    {
        private readonly IEventBus _eventBus;

        public TenantDomainEventHandler(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public async Task Handle(
            TenantDomainEvent notification,
            CancellationToken cancellationToken)
        {
            await _eventBus.PublishAsync(
                new TenantCreatedIntegrationEvent(
                    notification.tenatnId,
                    notification.code,
                    notification.name
                )
            );
        }
    }
}
