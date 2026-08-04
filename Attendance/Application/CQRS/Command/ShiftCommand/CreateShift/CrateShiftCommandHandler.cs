using Attendance.Application.Option;

namespace Attendance.Application.CQRS.Command.ShiftCommand.CreateShift
{
    public class UpdateShiftCommandHandler : BaseHandler, IRequestHandler<CreateShiftCommand, ResultT<Guid>>
    {
        public UpdateShiftCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(CreateShiftCommand request, CancellationToken cancellationToken)
        {
            var shift = await _unitOfWork.ShiftReposatory
                 .GetAsEnumerable(x => x.TenantId == TenantId && x.Name == request.Name);

            if (shift.Any())
                return ResultT<Guid>.Failure(new Error("CreateShift.AlredyExit", "Alredy Exit", ErrorType.Conflict));

            var CreateShift = new Domain.Entities.Shift(request.Name, request.StartTime,
                request.EndTime, request.GracePeriodMinutes, request.BreakMinutes, request.IsNightShift, TenantId);

            await _unitOfWork.ShiftReposatory.Create(CreateShift);

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(CreateShift.PublicId);
        }
    }
}
