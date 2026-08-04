namespace Attendance.Application.CQRS.Command.ShiftAssignmentCommand.CreateShiftAssignment
{
    public class UpdateShiftAssignmentValidator :AbstractValidator<CreateShiftAssignmentCommand>
    {
        public UpdateShiftAssignmentValidator()
        {
            RuleFor(c => c.employeeId)
                .NotEmpty();

            RuleFor(c => c.shiftId)
                .NotEmpty();

            RuleFor(x => x.fromDate)
                .NotEmpty();

            When(x => x.toDate.HasValue, () =>
            {
                RuleFor(x => x.toDate!.Value)
                    .GreaterThan(x => x.fromDate)
                    .WithMessage("ToDate must be greater than FromDate.");
            });
        }
    }
}
