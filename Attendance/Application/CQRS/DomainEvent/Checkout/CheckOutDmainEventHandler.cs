namespace Attendance.Application.CQRS.DomainEvent.Checkout
{
    public class CheckOutDmainEventHandler : INotificationHandler<CheckOutDomainEvent>
    {
        private readonly ILogger<CheckOutDmainEventHandler> _logger;
        private readonly IEventBus _eventBus;

        public CheckOutDmainEventHandler(ILogger<CheckOutDmainEventHandler> logger,
            IEventBus eventBus)
        {
            _logger = logger;
            _eventBus = eventBus;
        }

        public async Task Handle(CheckOutDomainEvent notification, CancellationToken cancellationToken)
        {
            await _eventBus.PublishAsync(new CheckoutIntegrationEvent(notification.employeeId,
                notification.tenantId,
                notification.shiftId,
                notification.checkOut,
                notification.WorkedMinutes,
                notification.LateMinutes,
                notification.OvertimeMinutes,
                notification.EarlyLeaveMinutes));

            _logger.LogInformation("CheckoutIntegrationEvent published for Checkout {employeeId}",
               notification.employeeId);
        }
    }
}
