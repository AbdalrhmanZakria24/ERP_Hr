namespace Attendance.Application.CQRS.Query.AttendanceQuey.GetAllAttendance
{
    public class GetAllAttendanceQueryHandler : BaseHandler,IRequestHandler<GetAllAttendanceQuery, ResultT<IList<GetOne>>>
    {
        public GetAllAttendanceQueryHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {
        }
        public async Task<ResultT<IList<GetOne>>> Handle(GetAllAttendanceQuery request, CancellationToken cancellationToken)
        {
            var attendance = await _unitOfWork.Attendancesreposatory
                .GetAsEnumerable(x=> x.TenantId == TenantId,
                new System.Linq.Expressions.Expression<Func<Attendances, object>>[]
                {
                    x=>x.Shift
                });

            if (attendance is null || !attendance.Any())
                return ResultT<IList<GetOne>>.Failure(new Error("Attendance.NotFound", "Not found attendance", ErrorType.NotFound));

            var response = attendance.Adapt<IList<GetOne>>();

            

            return ResultT<IList<GetOne>>.Success(response);
        }
    }
}
