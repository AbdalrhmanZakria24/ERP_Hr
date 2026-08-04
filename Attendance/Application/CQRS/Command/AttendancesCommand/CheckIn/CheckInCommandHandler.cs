namespace Attendance.Application.CQRS.Command.AttendancesCommand.CheckIn
{
    public class CheckInCommandHandler :BaseHandler ,IRequestHandler<CheckInCommand, ResultT<Guid>>
    {
        public CheckInCommandHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {  
        }
        public async Task<ResultT<Guid>> Handle(CheckInCommand request, CancellationToken cancellationToken)
        {
            var check = await _unitOfWork.Attendancesreposatory
                .GetOne(x=>x.EmployeeId == request.employeeId &&
                x.TenantId == TenantId &&
                x.AttendanceDate == DateOnly.FromDateTime(DateTime.UtcNow));

            if (check is not null)
                return ResultT<Guid>.Failure(new Error("CheckIn.alreadyExit", "Employee has already checked in today.", ErrorType.Conflict));

            var shift = await _unitOfWork.ShiftReposatory.GetOne(x => x.PublicId == request.shiftId &&
            x.TenantId == TenantId);

            if (shift is null)
                return ResultT<Guid>.Failure(new Error("Shift.NotFoun", "Cann't found shift", ErrorType.NotFound));

            if (!shift.IsActive)
            {
                return ResultT<Guid>.Failure(
                    new Error(
                        "Shift.Inactive",
                        "Shift is inactive.",
                        ErrorType.Conflict));
            }

            var assignment = await _unitOfWork.ShiftAssignmentReposatory
                .GetOne(x => x.EmployeeId == request.employeeId &&
                x.ShiftId == shift.Id &&
                x.TenantId == TenantId);

            if (assignment is null)
            {   
                return ResultT<Guid>.Failure(
                    new Error(
                        "ShiftAssignment.NotFound",
                        "Employee is not assigned to this shift.",
                        ErrorType.Conflict));
            }

            var attendance = new Attendances(request.employeeId,
                shift.Id,TenantId,
                DateOnly.FromDateTime(DateTime.UtcNow),
                DateTime.UtcNow,
                null,
                shift.StartTime,
                shift.EndTime,
                shift.BreakMinutes,
                shift.GracePeriodMinutes,
                AttendanceStatus.Present,
                request.Notes,request
                .DeviceId);

            await _unitOfWork.Attendancesreposatory.Create(attendance);
            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(attendance.PublicId);
            
        }
    }
}
