namespace Leave.Application.CQRS.Query.LeaveBalcnceQuery.GetOneLeaveBalance
{
    public class GetOneLeaveBalanceQueyHandler : BaseHandler,IRequestHandler<GetOneLeaveBalanceQuey, ResultT<GetLeaveBalance>>
    {
        public GetOneLeaveBalanceQueyHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<GetLeaveBalance>> Handle(GetOneLeaveBalanceQuey request, CancellationToken cancellationToken)
        {
            var leaveBalance = await _unitOfWork.LeaveBalanceReposatory
                .GetOne(x => x.TenantId == TenantId &&
                x.PublicId == request.leaveBalanceId,[x => x.LeaveType]);

            if (leaveBalance is null)
                return ResultT<GetLeaveBalance>.Failure(new Error("LeaveBalance.Notfound",
                    "Not found leave balance", ErrorType.NotFound));

            var result = leaveBalance.Adapt<GetLeaveBalance>();

            return ResultT<GetLeaveBalance>.Success(result);
        }
    }
}
