namespace Attendance.Application.CQRS.Query.ShiftQuery.GetOneShift
{
    public class GetOneShiftValidator:AbstractValidator<GetOneShiftQuery>
    {
        public GetOneShiftValidator()
        {
            RuleFor(c=>c.shiftId)
                .NotEmpty();
        }
    }
}
