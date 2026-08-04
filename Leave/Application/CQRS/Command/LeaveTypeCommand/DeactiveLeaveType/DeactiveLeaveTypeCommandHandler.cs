namespace Leave.Application.CQRS.Command.LeaveTypeCommand.DeactiveLeaveType
{
    public class DeactiveLeaveTypeCommandHandler : BaseHandler, IRequestHandler<DeactiveLeaveTypeCommand, ResultT<Guid>>
    {
        public DeactiveLeaveTypeCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(DeactiveLeaveTypeCommand request, CancellationToken cancellationToken)
        {
            var ckeck = await _unitOfWork.LeaveTypeReposatory
                .GetOne(x => x.PublicId == request.leaveTypeId &&
                x.TenantId == TenantId);

            if (ckeck == null)
                return ResultT<Guid>.Failure(new Error("Leavetype.notFound",
                    "Leave type not found", ErrorType.NotFound));

            if (!ckeck.IsActive)
                return ResultT<Guid>.Success(ckeck.PublicId);

            ckeck.Deactivate();

            await _unitOfWork.CommaitAsync(cancellationToken);

            return ResultT<Guid>.Success(ckeck.PublicId);
        }
    }
}
