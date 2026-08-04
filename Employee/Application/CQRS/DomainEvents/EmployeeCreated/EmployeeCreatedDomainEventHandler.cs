using BuildingBlocks.Messaging.Abstractions;

namespace Employee.Application.CQRS.DomainEvents.EmployeeCreated
{
    public class EmployeeCreatedDomainEventHandler : INotificationHandler<EmployeeCreatedDomainEvent>
    {
        private readonly ILogger<EmployeeCreatedDomainEventHandler> _logger;
        private readonly IEventBus _eventBus;

        public EmployeeCreatedDomainEventHandler(ILogger<EmployeeCreatedDomainEventHandler> logger, IEventBus eventBus)
        {
            _logger = logger;
            _eventBus = eventBus;
        }

        public async Task Handle(EmployeeCreatedDomainEvent notification, CancellationToken cancellationToken)
        {
            await _eventBus.PublishAsync(new EmployeeCreatedIntegrationEvent(notification.EmployeeId,
                notification.TenantId,notification.FirstName,notification.LastName));

            _logger.LogInformation(
          "EmployeeCreatedIntegrationEvent published for Employee {EmployeeId}",
          notification.EmployeeId);
        }
    }
}
