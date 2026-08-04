namespace Leave.Application.CQRS.Command.LeaveRequestCommand.UpdateLeaveRequest
{
    public class UpdateLeaveRequestCommandHandler : BaseHandler, IRequestHandler<UpdateLeaveRequestCommand, ResultT<Guid>>
    {
        public UpdateLeaveRequestCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(UpdateLeaveRequestCommand request, CancellationToken cancellationToken)
        {

            var leaveRequest = await _unitOfWork.LeaveRequestreposatory
                .GetOne(x => x.TenantId == TenantId &&
                x.PublicId == request.leaveRequestId);

            if (leaveRequest is null)
                return ResultT<Guid>.Failure(new Error("LeaveRequest.NotFound",
                    "Leave request not found.", ErrorType.NotFound));

            if (leaveRequest.Status != LeaveRequestStatus.Pending)
                return ResultT<Guid>.Failure(new Error("LeaveRequest.NotValid",
                    "Leave request not valid.", ErrorType.Forbidden));

            var overlap = await _unitOfWork.LeaveRequestreposatory
                .GetOne(
                x => x.TenantId == TenantId &&
                x.EmployeeId == leaveRequest.EmployeeId &&
                x.PublicId != leaveRequest.PublicId &&
                x.Status != LeaveRequestStatus.Rejected &&
                request.startDate <= x.EndDate &&
                request.endDate >= x.StartDate);

            if (overlap is not null)
                return ResultT<Guid>.Failure(new Error("LeaveRequest.Conflict",
                    "Employee already has a leave request during this period.",
                    ErrorType.Conflict));

            var leaveType = await _unitOfWork.LeaveTypeReposatory
               .GetOne(x => x.TenantId == TenantId &&
               x.PublicId == request.leaveTypeId);

            if (leaveType == null)
                return ResultT<Guid>.Failure(new Error("LeaveType.NotFound",
                    "Not found  leave type", ErrorType.NotFound));

            var leaveBalance = await _unitOfWork.LeaveBalanceReposatory
                .GetOne(c => c.TenantId == TenantId &&
                c.EmployeeId == leaveRequest.EmployeeId &&
                c.LeaveTypeId == leaveType.Id);

            if (leaveBalance == null)
                return ResultT<Guid>.Failure(new Error("LeaveBalance.NotFound",
                    "Not found  leave balance", ErrorType.NotFound));

            if (request.startDate is not null || request.endDate is not null)
            {
                var requestedDays = request.endDate!.Value.DayNumber - request.startDate!.Value.DayNumber + 1;

                if (leaveBalance.RemainingDays < requestedDays)
                    return ResultT<Guid>.Failure(new Error("LeaveBalance.notValid",
                        "leave balance is not valid", ErrorType.Forbidden));
            }

            leaveRequest.Update(leaveType.Id, request.startDate, request.endDate, request.reason);

            await _unitOfWork.CommaitAsync(cancellationToken);

            return ResultT<Guid>.Success(leaveRequest.PublicId);

        }
    }
}
