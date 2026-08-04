namespace Attendance.Application.CQRS.Command.HolidayCommand.UpdateHoliday
{
    public class UpdateWeekendCommandHandler : BaseHandler, IRequestHandler<UpdateHolidayCommand, ResultT<Guid>>
    {
        public UpdateWeekendCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(UpdateHolidayCommand request, CancellationToken cancellationToken)
        {
            if(request.name is not null)
            {
                var exists = (await _unitOfWork.HolidayReposatory
               .GetAsEnumerable(x => x.TenantId == TenantId && x.Name == request.name && x.Date == request.date && x.PublicId != request.HolidayId)).Any();

                if (exists)
                {
                    return ResultT<Guid>.Failure(
                        new Error("UpdateHoliday.AlreadyExists", "Holiday name already exists.", ErrorType.Conflict));
                }
            }
           
            var Holiday = await _unitOfWork.HolidayReposatory
                 .GetOne(x => x.TenantId == TenantId && x.PublicId == request.HolidayId);

            if (Holiday is null)
                return ResultT<Guid>.Failure(new Error("UpdateHoliday.NotFound", "Holiday not found", ErrorType.NotFound));

            Holiday.Update(request.name, request.date, request.isRecurring,request.IsPaid);

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(Holiday.PublicId);
        }
    }
}
