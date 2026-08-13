using Notification.Application.Comman;

namespace Notification.Application.CQRS.Command.NotificationCommand.CreateNotification
{
    public class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationSender _notificationSender;

        public CreateNotificationCommandHandler(
            IUnitOfWork unitOfWork,
            INotificationSender notificationSender)
        {
            _unitOfWork = unitOfWork;
            _notificationSender = notificationSender;
        }

        public async Task<ResultT<Guid>> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
        {
            if (request.referenceId.HasValue)
            {
                var exists = await _unitOfWork.NotificationsResposatory.GetAsEnumerable(
                    x =>
                        x.TenantId == request.tenantId &&
                        x.ReceiverId == request.receiverId &&
                        x.Type == request.type &&
                        x.ReferenceId == request.referenceId);

                if (exists.Any())
                    return ResultT<Guid>.Failure(new Error("Notification.alreadyExit",
                        "Notification already exists.",ErrorType.Conflict));
            }

            var notification = new Notifications(
                request.receiverId,
                request.title,
                request.message,
                request.type,
                request.channel,
                request.tenantId);

            if (request.referenceId.HasValue)
            {
                notification.SetReference(request.referenceId.Value);
            }

            await _unitOfWork.NotificationsResposatory.Create(notification,cancellationToken);

            await _unitOfWork.Commite(cancellationToken);

            await _notificationSender.SendAsync(
    notification.ReceiverId,
    new
    {
        notification.PublicId,
        notification.Title,
        notification.Message,
        notification.Type,
        notification.Channel,
        notification.Status,
        notification.IsRead
    });

            return ResultT<Guid>.Success(notification.PublicId);
        }
    }
}
