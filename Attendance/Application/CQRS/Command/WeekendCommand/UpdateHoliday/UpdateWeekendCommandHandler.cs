namespace Attendance.Application.CQRS.Command.WeekendCommand.UpdateWeekend
{
    public class UpdateWeekendCommandHandler : BaseHandler, IRequestHandler<UpdateWeekendCommand, ResultT<Guid>>
    {
        public UpdateWeekendCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(UpdateWeekendCommand request, CancellationToken cancellationToken)
        {
            if(request.day is not null)
            {
                var exists = (await _unitOfWork.WeekendReposatory
               .GetAsEnumerable(x => x.TenantId == TenantId && x.Day == request.day && x.PublicId != request.WeekendId)).Any();

                if (exists)
                {
                    return ResultT<Guid>.Failure(
                        new Error("UpdateWeekend.AlreadyExists", "Weekend  already exists.", ErrorType.Conflict));
                }
            }
           
            var Weekend = await _unitOfWork.WeekendReposatory
                 .GetOne(x => x.TenantId == TenantId && x.PublicId == request.WeekendId);

            if (Weekend is null)
                return ResultT<Guid>.Failure(new Error("UpdateWeekend.NotFound", "Weekend not found", ErrorType.NotFound));

            Weekend.Update( request.day);

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(Weekend.PublicId);
        }
    }
}
