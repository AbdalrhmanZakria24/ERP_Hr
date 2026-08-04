namespace Attendance.Application.CQRS.Command.ShiftCommand.Active
{
    public class ActiveShiftCommandHandler : BaseHandler, IRequestHandler<ActiveShiftCommand, ResultT<Guid>>
    {
        public ActiveShiftCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(ActiveShiftCommand request, CancellationToken cancellationToken)
        {
          
            var shift = await _unitOfWork.ShiftReposatory
                 .GetOne(x => x.TenantId == TenantId && x.PublicId == request.ShiftId);

            if (shift is null)
                return ResultT<Guid>.Failure(new Error("ActivateShift.NotFound", "Shift not found", ErrorType.NotFound));

           if(shift.IsActive)
                return ResultT<Guid>.Success(shift.PublicId);

            shift.Active();

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(shift.PublicId);
        }
    }
}
