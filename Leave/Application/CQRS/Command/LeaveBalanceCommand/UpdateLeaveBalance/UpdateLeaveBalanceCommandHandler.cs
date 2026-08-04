namespace Leave.Application.CQRS.Command.LeaveBalanceCommand.UpdateLeaveBalance
{
    public class UpdateLeaveBalanceCommandHandler : BaseHandler, IRequestHandler<UpdateLeaveBalanceCommand, ResultT<Guid>>
    {
        public UpdateLeaveBalanceCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(UpdateLeaveBalanceCommand request, CancellationToken cancellationToken)
        {
            var leaveBalance = await _unitOfWork.LeaveBalanceReposatory
                .GetOne(x => x.TenantId == TenantId &&
                x.PublicId == request.leaveBalanceId, new System.Linq.Expressions.Expression<Func<LeaveBalance, object>>[]
                {
                    x=>x.LeaveType
                });

            if (leaveBalance == null)
                return ResultT<Guid>.Failure(new Error("LeaveBalance.NotFound",
                    "Leave balance is not found",ErrorType.NotFound));

            leaveBalance.Update(request.usedDays, request.year);

            await _unitOfWork.CommaitAsync(cancellationToken);

            return ResultT<Guid>.Success(leaveBalance.PublicId);
        }
    }
}
