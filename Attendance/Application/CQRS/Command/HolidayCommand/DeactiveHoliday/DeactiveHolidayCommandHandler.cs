namespace Attendance.Application.CQRS.Command.HolidayCommand.DeactiveHoliday
{
    public class DeactiveHolidayCommandHandler : BaseHandler, IRequestHandler<DeactiveHolidayCommand, ResultT<Guid>>
    {
        public DeactiveHolidayCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(DeactiveHolidayCommand request, CancellationToken cancellationToken)
        {
          
            var Holiday = await _unitOfWork.HolidayReposatory
                 .GetOne(x => x.TenantId == TenantId && x.PublicId == request.HolidayId);

            if (Holiday is null)
                return ResultT<Guid>.Failure(new Error("DeactivateHoliday.NotFound", "Holiday not found", ErrorType.NotFound));

           if(!Holiday.IsActive)
                return ResultT<Guid>.Success(Holiday.PublicId);

            Holiday.Deactive();

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(Holiday.PublicId);
        }
    }
}
