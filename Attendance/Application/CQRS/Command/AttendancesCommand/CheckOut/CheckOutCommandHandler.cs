using System.Net.NetworkInformation;

namespace Attendance.Application.CQRS.Command.AttendancesCommand.CheckOut
{
    public class CheckOutCommandHandler : BaseHandler,IRequestHandler<CheckOutCommand, ResultT<CheckOutResponse>>
    {
        public CheckOutCommandHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {
        }
        public async Task<ResultT<CheckOutResponse>> Handle(CheckOutCommand request, CancellationToken cancellationToken)
        {

            var shift = await _unitOfWork.ShiftReposatory
                .GetOne(x => x.TenantId == TenantId &&
                x.PublicId == request.shiftId);

            if (shift is null)
                return ResultT<CheckOutResponse>.Failure(new Error("Shift.NotFound", "Cann't found shift",ErrorType.NotFound));

            var attendance = await _unitOfWork.Attendancesreposatory
                .GetOne(x=>x.EmployeeId == request.employeeId &&
                x.TenantId == TenantId &&
                x.ShiftId == shift.Id &&
                x.AttendanceDate == DateOnly.FromDateTime(DateTime.UtcNow)&&
                x.CheckOut == null);

            if (attendance is null)
                return ResultT<CheckOutResponse>.Failure(new Error("CheckOut.notFound", "Check in first", ErrorType.NotFound));

            attendance.AssignmentCheckOut(DateTime.UtcNow);
            attendance.CalculateAttendance();
            attendance.AssignmentStatus(AttendanceStatus.Completed);
            await _unitOfWork.CommiteAsync(cancellationToken);

            var response = new CheckOutResponse(attendance.CheckIn,attendance.CheckOut,attendance.GracePeriodMinutes,
                attendance.WorkedMinutes,attendance.LateMinutes,attendance.OvertimeMinutes
                ,attendance.EarlyLeaveMinutes,attendance.AttendanceDate);
               
            return ResultT<CheckOutResponse>.Success(response);
        }
    }
}
