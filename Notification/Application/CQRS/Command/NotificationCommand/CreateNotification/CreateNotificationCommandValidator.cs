namespace Notification.Application.CQRS.Command.NotificationCommand.CreateNotification
{
    public class CreateNotificationCommandValidator :AbstractValidator<CreateNotificationCommand>
    {
        public CreateNotificationCommandValidator()
        {
            RuleFor(c=>c.receiverId)
                .NotEmpty();
            RuleFor(c=>c.title)
                .NotEmpty();
            RuleFor(c=>c.message)
                .NotEmpty();
            RuleFor(c=>c.type)
                .NotEmpty();
            RuleFor(c=>c.channel)
                .NotEmpty();
        }
    }
}
