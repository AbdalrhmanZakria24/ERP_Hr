namespace Attendance.Application.CQRS.Command.ShiftAssignmentCommand.UpdateShiftAssignment
{
    public class UpdateShiftAssignmentValidator :AbstractValidator<UpdateShiftAssignmentCommand>
    {
        public UpdateShiftAssignmentValidator()
        {

            When(x => x.toDate.HasValue || x.fromDate.HasValue, () =>
            {
                RuleFor(x => x.fromDate)
                    .NotNull();

                RuleFor(x => x.toDate)
                    .NotNull();
            });
        }
    }
}
