namespace Leave.Application.CQRS.Command.LeaveBalanceCommand.RemoveLeaveBalance
{
    public class RemoveLeaveBalanceCommandHandler : BaseHandler, IRequestHandler<RemoveLeaveBalanceCommand, ResultT<Guid>>
    {
        public RemoveLeaveBalanceCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(RemoveLeaveBalanceCommand request, CancellationToken cancellationToken)
        {
            var leaveBalance = await _unitOfWork.LeaveBalanceReposatory
                .GetOne(x=>x.TenantId ==TenantId &&
                x.PublicId == request.leaveBalanceId);

            if (leaveBalance == null)
                return ResultT<Guid>.Failure(new Error("LeaveBalance.NotFound",
                    "Leave balance not found",ErrorType.NotFound));

             _unitOfWork.LeaveBalanceReposatory.Remove(leaveBalance);

            await _unitOfWork.CommaitAsync(cancellationToken);

            return ResultT<Guid>.Success(leaveBalance.PublicId);
        }
    }
}
