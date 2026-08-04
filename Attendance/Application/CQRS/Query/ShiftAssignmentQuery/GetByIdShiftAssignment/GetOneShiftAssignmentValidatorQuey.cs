namespace Attendance.Application.CQRS.Query.ShiftAssignmentQuery.GetByIdShiftAssignment
{
    public class GetOneShiftAssignmentValidatorQuey :AbstractValidator<GetOneShiftAssignmentQuey>
    {
        public GetOneShiftAssignmentValidatorQuey()
        {
            RuleFor(c => c.shiftAssignmentId)
                .NotEmpty();
        }
    }
}
