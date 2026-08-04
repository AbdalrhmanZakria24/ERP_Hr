namespace Attendance.Application.CQRS.Query.WeekendQuery.GetAllWeekend
{
    public class GetAllWeekendQueyHandler : BaseHandler, IRequestHandler<GetAllWeekendQuery, ResultT<IReadOnlyList<GetWeekend>>>
    {
        public GetAllWeekendQueyHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {     
        }
        public async Task<ResultT<IReadOnlyList<GetWeekend>>> Handle(GetAllWeekendQuery request, CancellationToken cancellationToken)
        {
            var weekend = await _unitOfWork.WeekendReposatory.GetAsEnumerable();
            var result = weekend.Adapt<IReadOnlyList<GetWeekend>>();
            return ResultT<IReadOnlyList<GetWeekend>>.Success(result);
        }
    }
}
