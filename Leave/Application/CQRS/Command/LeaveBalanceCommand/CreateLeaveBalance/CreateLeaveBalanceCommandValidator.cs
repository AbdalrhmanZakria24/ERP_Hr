namespace Leave.Application.CQRS.Command.LeaveBalanceCommand.CreateLeaveBalance
{
    public class CreateLeaveBalanceCommandValidator:AbstractValidator<CreateLeaveBalanceCommand>
    {
        public CreateLeaveBalanceCommandValidator()
        {
            RuleFor(c=>c.employeeId)
                .NotEmpty();

            RuleFor(c => c.leaveTypeId)
                .NotEmpty();

            RuleFor(x=>x.usedDays)
                .NotNull();

            RuleFor(c => c.year)
                .NotNull();
        }
    }
}
