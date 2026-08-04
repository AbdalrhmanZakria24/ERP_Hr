namespace Attendance.Application.CQRS.Command.AttendancesCommand.UpdateAttendance
{
    public class UpdateAttendanceCommandHandler : BaseHandler,IRequestHandler<UpdateAttendanceCommand, ResultT<CheckOutResponse>>
    {
        public UpdateAttendanceCommandHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {
        }
        public async Task<ResultT<CheckOutResponse>> Handle(UpdateAttendanceCommand request, CancellationToken cancellationToken)
        {
            var attendance = await _unitOfWork.Attendancesreposatory
                .GetOne(x=>x.PublicId == request.attendanceId && x.TenantId ==TenantId);

            if (attendance is null)
                return ResultT<CheckOutResponse>.Failure(new Error("attendance.NotFound", "Not found", ErrorType.NotFound));

            if(request.shiftId is not null)
            {
                var shift = await _unitOfWork.ShiftReposatory
                    .GetOne(x=>x.PublicId == request.shiftId &&
                    x.TenantId == TenantId);

                if (shift is null)
                    return ResultT<CheckOutResponse>.Failure(new Error("shift.NotFound", "Not found", ErrorType.NotFound));

                var shiftAssignment = await _unitOfWork.ShiftAssignmentReposatory
                    .GetOne(c=>c.ShiftId == shift.Id && 
                    c.EmployeeId == attendance.EmployeeId&&
                    c.TenantId == TenantId);

                if(shiftAssignment is null)
                    return ResultT<CheckOutResponse>.Failure(new Error("shiftAssignment.NotFound", "Not found", ErrorType.NotFound));

                attendance.AssignmentShiftId(shift.Id);
                attendance.AssignmentStartTime(shift.StartTime);
                attendance.AssignmentEndTime(shift.EndTime);
                attendance.AssignmentBreakMinutes(shift.BreakMinutes);
                attendance.AssignmentGracePeriodMinutes(shift.GracePeriodMinutes);

            }

            if (request.checkIn is not null)
            {
                attendance.AssignmentCheckIn(request.checkIn.Value);
            }

            if (request.checkOut is not null)
            {
                attendance.AssignmentCheckOut(request.checkOut.Value);
            }

            if (request.attendanceDate is not null)
            {
                attendance.AssignmentData(request.attendanceDate.Value);
            }

            if (request.status is not null)
            {
                attendance.AssignmentStatus(request.status.Value);
            }

            if (request.notes is not null)
            {
                attendance.AssignmentNotes(request.notes);
            }

            if (request.deviceId is not null)
            {
                attendance.AssignmentDeviceId(request.deviceId);
            }


            attendance.Recalculate();
            attendance.ActiveIsManual();

            await _unitOfWork.CommiteAsync(cancellationToken);

            var respone = new CheckOutResponse(attendance.CheckIn, attendance.CheckOut,
                attendance.GracePeriodMinutes, attendance.WorkedMinutes, attendance.LateMinutes,
                attendance.OvertimeMinutes, attendance.EarlyLeaveMinutes,
                attendance.AttendanceDate);

            return ResultT<CheckOutResponse>.Success(respone);
        }
    }
}
