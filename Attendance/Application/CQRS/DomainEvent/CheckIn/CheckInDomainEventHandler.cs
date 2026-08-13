namespace Attendance.Application.CQRS.DomainEvent.CheckIn
{
    public class CheckInDomainEventHandler : INotificationHandler<CheckInDmainEvent>
    {
        private readonly ILogger<CheckInDomainEventHandler> _logger;
        private readonly IEventBus _eventBus;

        public CheckInDomainEventHandler(ILogger<CheckInDomainEventHandler> logger,
            IEventBus eventBus)
        {
            _logger = logger;
            _eventBus = eventBus;
        }
        public async Task Handle(CheckInDmainEvent notification, CancellationToken cancellationToken)
        {
            await _eventBus.PublishAsync(new CheckInIntegrationEvent(notification.employeeId,
                notification.checkIn,notification.shiftId,notification.tenantId));

            _logger.LogInformation("CheckInIntegrationEvent published for CheckIn {employeeId}",
                notification.employeeId);
        }
    }
}
