namespace Attendance.Application.CQRS.Query.HolidayQuery.GetByIdHoliday
{
    public class GetByIdHolidayQueryValidator:AbstractValidator<GetByIdHolidayQuery>
    {
        public GetByIdHolidayQueryValidator()
        {
            RuleFor(c => c.holidayId)
                .NotEmpty();
        }
    }
}
