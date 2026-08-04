namespace Leave.Application.CQRS.Command.LeaveTypeCommand.UpdateLeaveType
{
    public class UpdateLeaveTypeCommandHandler : BaseHandler, IRequestHandler<UpdateLeaveTypeCommand, ResultT<Guid>>
    {
        public UpdateLeaveTypeCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(UpdateLeaveTypeCommand request, CancellationToken cancellationToken)
        {
            var exists = await _unitOfWork.LeaveTypeReposatory.GetAsEnumerable(
                x => x.PublicId != request.leaveTypeId &&
                x.TenantId == TenantId &&
                x.Name == request.name);

            if (exists.Any())
            {
                return ResultT<Guid>.Failure(
                    new Error(
                        "LeaveType.Conflict",
                        "Leave type already exists.",
                        ErrorType.Conflict));
            }

            var leaveType = await _unitOfWork.LeaveTypeReposatory
                .GetOne(c => c.PublicId == request.leaveTypeId &&
                c.TenantId == TenantId,
                Tracking: true);

            if (leaveType == null)
                return ResultT<Guid>.Failure(new Error("LeavType.NotFound",
                    "Not found leave type", ErrorType.NotFound));

            leaveType.Update(request.name, request.defaultDays, request.isPaid,
                request.requiresApproval);

            await _unitOfWork.CommaitAsync(cancellationToken);

            return ResultT<Guid>.Success(leaveType.PublicId);
        }
    }
}
