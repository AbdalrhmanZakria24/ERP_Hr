namespace Attendance.Application.CQRS.Command.ShiftCommand.UpdateShift
{
    public class DeactiveShiftCommandHandler : BaseHandler, IRequestHandler<DeactiveShiftCommand, ResultT<Guid>>
    {
        public DeactiveShiftCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(DeactiveShiftCommand request, CancellationToken cancellationToken)
        {
            var exists = (await _unitOfWork.ShiftReposatory
                .GetAsEnumerable(x => x.TenantId == TenantId &&x.Name == request.Name &&x.PublicId != request.ShiftId)).Any();

            if (exists)
            {
                return ResultT<Guid>.Failure(
                    new Error("UpdateShift.AlreadyExists","Shift name already exists.",ErrorType.Conflict));
            }
            var shift = await _unitOfWork.ShiftReposatory
                 .GetOne(x => x.TenantId == TenantId && x.PublicId == request.ShiftId);

            if (shift is null)
                return ResultT<Guid>.Failure(new Error("UpdateShift.NotFound", "Shift not found", ErrorType.NotFound));

            shift.Update(request.Name, request.StartTime, request.EndTime, request.GracePeriodMinutes,
                request.BreakMinutes, request.IsNightShift);

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(shift.PublicId);
        }
    }
}
