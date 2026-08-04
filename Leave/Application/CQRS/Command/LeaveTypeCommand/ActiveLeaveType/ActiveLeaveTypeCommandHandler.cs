namespace Leave.Application.CQRS.Command.LeaveTypeCommand.ActiveLeaveType
{
    public class ActiveLeaveTypeCommandHandler : BaseHandler,IRequestHandler<ActiveLeaveTypeCommand, ResultT<Guid>>
    {
        public ActiveLeaveTypeCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<Guid>> Handle(ActiveLeaveTypeCommand request, CancellationToken cancellationToken)
        {
            var ckeck = await _unitOfWork.LeaveTypeReposatory
                .GetOne(x=> x.PublicId == request.leaveTypeId&&
                x.TenantId == TenantId);

            if (ckeck == null)
                return ResultT<Guid>.Failure(new Error("Leavetype.notFound",
                    "Leave type not found",ErrorType.NotFound));

           if(ckeck.IsActive)
                return ResultT<Guid>.Success(ckeck.PublicId);

            ckeck.Activate();

            await  _unitOfWork.CommaitAsync(cancellationToken);
            
            return ResultT<Guid>.Success(ckeck.PublicId);
        }
    }
}
