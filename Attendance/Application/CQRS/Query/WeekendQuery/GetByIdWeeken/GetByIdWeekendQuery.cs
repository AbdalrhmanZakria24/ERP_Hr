namespace Attendance.Application.CQRS.Query.WeekendQuery.GetByIdWeeken
{
    public sealed record GetByIdWeekendQuery(Guid weekendPublicId)
        : IRequest<ResultT<GetWeekend>>;
}
