namespace Attendance.Application.CQRS.Query.AttendanceQuey.GetOneAttendance
{
    public class GetByIdAttendanceQueryHandler : BaseHandler,IRequestHandler<GetByIdAttendanceQuery, ResultT<GetOne>>
    {
        public GetByIdAttendanceQueryHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {
        }
        public async Task<ResultT<GetOne>> Handle(GetByIdAttendanceQuery request, CancellationToken cancellationToken)
        {
            var attendance = await _unitOfWork.Attendancesreposatory
                .GetOne(x=>x.PublicId == request.attendanceId && x.TenantId == TenantId,
                new System.Linq.Expressions.Expression<Func<Attendances, object>>[]
                {
                    x=>x.Shift
                });

            if (attendance == null)
                return ResultT<GetOne>.Failure(new Error("Attendance.NotFound", "Not found attendance", ErrorType.NotFound));

            var response = attendance.Adapt<GetOne>();

            
            return ResultT<GetOne>.Success(response);
        }
    }
}
