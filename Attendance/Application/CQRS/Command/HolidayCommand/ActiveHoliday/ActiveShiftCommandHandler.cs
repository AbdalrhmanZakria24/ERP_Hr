namespace Attendance.Application.CQRS.Command.HolidayCommand.ActiveHoliday
{
    public class ActiveHolidayCommandHandler : BaseHandler, IRequestHandler<ActiveHolidayCommand, ResultT<Guid>>
    {
        public ActiveHolidayCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(ActiveHolidayCommand request, CancellationToken cancellationToken)
        {
          
            var Holiday = await _unitOfWork.HolidayReposatory
                 .GetOne(x => x.TenantId == TenantId && x.PublicId == request.HolidayId);

            if (Holiday is null)
                return ResultT<Guid>.Failure(new Error("ActivateHoliday.NotFound", "Holiday not found", ErrorType.NotFound));

           if(Holiday.IsActive)
                return ResultT<Guid>.Success(Holiday.PublicId);

            Holiday.Active();

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(Holiday.PublicId);
        }
    }
}
