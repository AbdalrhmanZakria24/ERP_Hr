using Attendance.Application.Option;

namespace Attendance.Application.CQRS.Command.HolidayCommand.CreateHoliday
{
    public class CreateHolidayCommandHandler : BaseHandler, IRequestHandler<CreateHolidayCommand, ResultT<Guid>>
    {
        public CreateHolidayCommandHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<Guid>> Handle(CreateHolidayCommand request, CancellationToken cancellationToken)
        {
            var Holiday = await _unitOfWork.HolidayReposatory
                 .GetAsEnumerable(x => x.TenantId == TenantId && x.Name == request.name && x.Date == request.date);

            if (Holiday.Any())
                return ResultT<Guid>.Failure(new Error("CreateHoliday.AlredyExit", "Alredy Exit", ErrorType.Conflict));

            var CreateHoliday = new Holiday(request.name, request.date, request.isRecurring, TenantId);

            await _unitOfWork.HolidayReposatory.Create(CreateHoliday);

            await _unitOfWork.CommiteAsync(cancellationToken);

            return ResultT<Guid>.Success(CreateHoliday.PublicId);
        }
    }
}
