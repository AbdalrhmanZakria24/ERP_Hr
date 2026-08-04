
namespace Attendance.Application.CQRS.Query.WeekendQuery.GetByIdWeeken
{
    public class GetByIdWeekendQueryHandler : BaseHandler, IRequestHandler<GetByIdWeekendQuery, ResultT<GetWeekend>>
    {
        public GetByIdWeekendQueryHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {
        }

        public async Task<ResultT<GetWeekend>> Handle(GetByIdWeekendQuery request, CancellationToken cancellationToken)
        {
            var weekend = await _unitOfWork.WeekendReposatory
                .GetOne(c=>c.PublicId == request.weekendPublicId && c.TenantId == TenantId);

            if (weekend == null)
                return ResultT<GetWeekend>
                    .Failure(new Error("Weekend.notFound","Weekend not found",ErrorType.NotFound));

            var result = weekend.Adapt<GetWeekend>();

            return ResultT<GetWeekend>.Success(result);
        }
    }
}

