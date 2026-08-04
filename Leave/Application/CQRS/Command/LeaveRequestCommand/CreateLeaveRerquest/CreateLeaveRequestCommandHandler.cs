namespace Leave.Application.CQRS.Command.LeaveRequestCommand.CreateLeaveRerquest
{
    public class CreateLeaveRequestCommandHandler : BaseHandler, IRequestHandler<CreateLeaveRequestCommand, ResultT<Guid>>
    {
        public CreateLeaveRequestCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var leaveRequest = await _unitOfWork.LeaveRequestreposatory
                .GetOne(x => x.TenantId == TenantId &&
                x.EmployeeId == request.employeeId &&
                x.StartDate == request.startDate &&
                x.EndDate == request.endDate);

            if (leaveRequest is not null)
                return ResultT<Guid>.Failure(new Error("LeaveRequest.Conflict",
                    "Leave request already exists.", ErrorType.Conflict));

            var overlap = await _unitOfWork.LeaveRequestreposatory.GetOne(
              x => x.TenantId == TenantId &&
              x.EmployeeId == request.employeeId &&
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
                c.EmployeeId == request.employeeId &&
                c.LeaveTypeId == leaveType.Id);

            if(leaveBalance == null)
                return ResultT<Guid>.Failure(new Error("LeaveBalance.NotFound",
                    "Not found  leave balance", ErrorType.NotFound));

            var requestedDays = request.endDate.DayNumber - request.startDate.DayNumber + 1;

            if (leaveBalance.RemainingDays < requestedDays)
                return ResultT<Guid>.Failure(new Error("LeaveBalance.notValid",
                    "leave balance is not valid",ErrorType.Forbidden));
                

            var result = new LeaveRequest(request.employeeId, leaveType.Id, request.startDate,
                request.endDate, request.reason, TenantId);

            await _unitOfWork.LeaveRequestreposatory.Create(result, cancellationToken);

            await _unitOfWork.CommaitAsync(cancellationToken);

            return ResultT<Guid>.Success(result.PublicId);
        }
    }
}
