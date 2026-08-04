namespace Leave.Application.CQRS.Command.LeaveBalanceCommand.CreateLeaveBalance
{
    public class CreateLeaveBalanceCommandHandler : BaseHandler, IRequestHandler<CreateLeaveBalanceCommand, ResultT<Guid>>
    {
        public CreateLeaveBalanceCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(CreateLeaveBalanceCommand request, CancellationToken cancellationToken)
        {
            var leaveType = await _unitOfWork.LeaveTypeReposatory
                .GetOne(x=>x.PublicId == request.leaveTypeId &&
                x.TenantId == TenantId);

            if (leaveType == null)
                return ResultT<Guid>.Failure(new Error("LeaveType.NotFound",
                    "Not found leave type",ErrorType.NotFound));

            var balance = await _unitOfWork.LeaveBalanceReposatory
                .GetOne(x => x.TenantId == TenantId &&
                x.EmployeeId == request.employeeId &&
                x.LeaveTypeId == leaveType.Id &&
                x.Year == request.year, include: new System.Linq.Expressions.Expression<Func<LeaveBalance, object>>[]
                {
                    x=>x.LeaveType
                });

            if (balance is not null)
                return ResultT<Guid>.Failure(new Error("LeaveBalance.AlreadyExist"
                    ,"Leave balance is already exit",ErrorType.Conflict));


            var result = new LeaveBalance(request.employeeId,leaveType.Id,
                leaveType.DefaultDays,request.usedDays,request.year,TenantId);

            await _unitOfWork.LeaveBalanceReposatory.Create(result, cancellationToken);

            await _unitOfWork.CommaitAsync(cancellationToken);

            return ResultT<Guid>.Success(result.PublicId);

        }
    }
}
