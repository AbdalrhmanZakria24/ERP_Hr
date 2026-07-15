namespace Attendance.Application.CQRS.Command.ShiftCommand.DeactiveShift
{
    public class DeactiveShiftCommandHandler : BaseHandler, IRequestHandler<DeactiveShiftCommand, ResultT<Guid>>
    {
        public DeactiveShiftCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(DeactiveShiftCommand request, CancellationToken cancellationToken)
        {
          
            var shift = await _unitOfWork.ShiftReposatory
                 .GetOne(x => x.TenantId == TenantId && x.PublicId == request.ShiftId);

            if (shift is null)
                return ResultT<Guid>.Failure(new Error("DeactivateShift.NotFound", "Shift not found", ErrorType.NotFound));

           if(!shift.IsActive)
                return ResultT<Guid>.Success(shift.PublicId);

            shift.Deactive();

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(shift.PublicId);
        }
    }
}
