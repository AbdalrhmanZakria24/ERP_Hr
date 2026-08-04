namespace Attendance.Application.CQRS.Query.WeekendQuery.GetByIdWeeken
{
    public class GetByIdWeekendQueryValidator :AbstractValidator<GetByIdWeekendQuery>
    {
        public GetByIdWeekendQueryValidator()
        {
            RuleFor(c => c.weekendPublicId)
                .NotEmpty();
        }
    }
}
