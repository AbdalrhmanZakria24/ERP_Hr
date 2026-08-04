    namespace Leave.Application.CQRS.Command.LeaveApprovaCommand.CreateLeaveApprova
    {
        public class CreateLeaveApprovaCommandHandler : BaseHandler, IRequestHandler<CreateLeaveApprovaCommand, ResultT<Guid>>
        {
            public CreateLeaveApprovaCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
            {
            }

            public async Task<ResultT<Guid>> Handle(CreateLeaveApprovaCommand request, CancellationToken cancellationToken)
            {
                var leaveRequest = await _unitOfWork.LeaveRequestreposatory
                    .GetOne(x=>x.TenantId == TenantId &&
                    x.PublicId == request.leaveRequestId);

                if (leaveRequest is null)
                    return ResultT<Guid>.Failure(new Error("LeaveRequest.NotFound",
                        "Not found leave request",ErrorType.NotFound));

                if (request.status == LeaveRequestStatus.Pending)
                {
                    return ResultT<Guid>.Failure(
                        new Error(
                            "LeaveRequest.InvalidStatus",
                            "Pending is not a valid approval action.",
                            ErrorType.Validation));
                }

                if (leaveRequest.Status != LeaveRequestStatus.Pending)
                {
                    return ResultT<Guid>.Failure(
                        new Error(
                            "LeaveRequest.NotValid",
                            "Only pending requests can be approved or rejected.",
                            ErrorType.Forbidden));
                }

                if (request.status == LeaveRequestStatus.Approved)
                {
                    var balance = await _unitOfWork.LeaveBalanceReposatory.GetOne(
                        x => x.TenantId == TenantId &&
                             x.EmployeeId == leaveRequest.EmployeeId &&
                             x.LeaveTypeId == leaveRequest.LeaveTypeId &&
                             x.Year == leaveRequest.StartDate.Year);

                    if (balance is null)
                        return ResultT<Guid>.Failure(
                            new Error(
                                "LeaveBalance.NotFound",
                                "Leave balance not found.",
                                ErrorType.NotFound));

                    balance.AssigenmentUsedDays(leaveRequest.NumberOfDays);
                }

                var result = new LeaveApprovalHistory(leaveRequest.Id,UserId,
                    request.status,request.notes,TenantId);

                await _unitOfWork.LeaveApprovalHistoryReposatory.Create(result,cancellationToken);

                leaveRequest.UpdateStatus(request.status, UserId);

                await _unitOfWork.CommaitAsync(cancellationToken);

                return ResultT<Guid>.Success(result.PublicId);
            }
        }
    }
