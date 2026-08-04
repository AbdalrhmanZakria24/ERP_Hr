namespace Attendance.Application.CQRS.Command.WeekendCommand.CreateWeekend
{
    public class CrateWeekendCommandHandler : BaseHandler, IRequestHandler<CrateWeekendCommand, ResultT<Guid>>
    {
        public CrateWeekendCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(CrateWeekendCommand request, CancellationToken cancellationToken)
        {
            var Weekend = await _unitOfWork.WeekendReposatory
                 .GetAsEnumerable(x => x.TenantId == TenantId && x.Day == request.day);

            if (Weekend.Any())
                return ResultT<Guid>.Failure(new Error("CreateWeekend.AlreadyExists", "Already Exists ", ErrorType.Conflict));

            var CreateWeekend = new Weekend(request.day, TenantId);

            await _unitOfWork.WeekendReposatory.Create(CreateWeekend);

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(CreateWeekend.PublicId);
        }
    }
}
