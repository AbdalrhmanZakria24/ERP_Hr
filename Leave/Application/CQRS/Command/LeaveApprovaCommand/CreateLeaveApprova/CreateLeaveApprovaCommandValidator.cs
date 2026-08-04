    namespace Leave.Application.CQRS.Command.LeaveApprovaCommand.CreateLeaveApprova
    {
        public class CreateLeaveApprovaCommandValidator :AbstractValidator<CreateLeaveApprovaCommand>
        {
            public CreateLeaveApprovaCommandValidator()
            {
                RuleFor(c => c.leaveRequestId)
                    .NotEmpty();

                RuleFor(c => c.status)
                    .NotEmpty();


            }
        }
    }
