namespace Leave.Application.CQRS.Command.LeaveTypeCommand.CreateLeaveType
{
    public class CreateLeaveTypeHandlerCommand : BaseHandler, IRequestHandler<CreateLeaveTypeCommand, ResultT<Guid>>
    {
        public CreateLeaveTypeHandlerCommand(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(CreateLeaveTypeCommand request, CancellationToken cancellationToken)
        {
            var check = await _unitOfWork.LeaveTypeReposatory
                .GetAsEnumerable(c=>c.Name.ToLower() == request.name.Trim().ToLower()
                && c.TenantId == TenantId);

            if (check.Any())
                return ResultT<Guid>.Failure(new Error("LeaveType.confilct",
                    "Leave type already exist",ErrorType.Conflict));

            var result = new LeaveType(request.name,request.defaultDays,request.isPaid
                ,request.requiresApproval,TenantId);

            await _unitOfWork.LeaveTypeReposatory.Create(result,cancellationToken);

            await _unitOfWork.CommaitAsync(cancellationToken);

            return ResultT<Guid>.Success(result.PublicId);
        }
    }
}
