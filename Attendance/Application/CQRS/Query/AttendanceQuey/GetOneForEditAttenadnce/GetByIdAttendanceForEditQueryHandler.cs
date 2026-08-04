namespace Attendance.Application.CQRS.Query.AttendanceQuey.GetOneForEditAttenadnce
{
    public class GetByIdAttendanceForEditQueryHandler : BaseHandler,IRequestHandler<GetByIdAttendanceForEditQuery, ResultT<GetOne>>
    {
        public GetByIdAttendanceForEditQueryHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {
        }
        public async Task<ResultT<GetOne>> Handle(GetByIdAttendanceForEditQuery request, CancellationToken cancellationToken)
        {
            var attendance = await _unitOfWork.Attendancesreposatory
                .GetOne(x=>x.PublicId == request.attendanceId && x.TenantId == TenantId,
                new System.Linq.Expressions.Expression<Func<Attendances, object>>[]
                {
                    x=>x.Shift
                });

            if (attendance == null)
                return ResultT<GetOne>.Failure(new Error("Attendance.NotFound", "Not found attendance", ErrorType.NotFound));

           

            var response = new GetOne
            {
                ShiftPublicId = attendance.Shift.PublicId,
                AttendanceDate = attendance.AttendanceDate,
                CheckIn = attendance.CheckIn,
                CheckOut = attendance.CheckOut,
                Status = attendance.Status,
                Notes = attendance.Notes,
                DeviceId = attendance.DeviceId,
            };

            
            return ResultT<GetOne>.Success(response);
        }
    }
}
