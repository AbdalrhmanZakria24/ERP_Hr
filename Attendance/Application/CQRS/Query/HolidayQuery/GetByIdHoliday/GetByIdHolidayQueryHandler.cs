namespace Attendance.Application.CQRS.Query.HolidayQuery.GetByIdHoliday
{
    public class GetByIdHolidayQueryHandler : BaseHandler,IRequestHandler<GetByIdHolidayQuery, ResultT<GetHoliday>>
    {
        public GetByIdHolidayQueryHandler(ICurrentUser currentUser,IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {  
        }
        public async Task<ResultT<GetHoliday>> Handle(GetByIdHolidayQuery request, CancellationToken cancellationToken)
        {
            var holiday = await _unitOfWork.HolidayReposatory
                .GetOne(c=>c.TenantId == TenantId && c.PublicId == request.holidayId,
                cancellationToken:cancellationToken);

            if (holiday == null)
                return ResultT<GetHoliday>
                    .Failure(new Error("Holiday.NotFound", "Holiday not found.", ErrorType.NotFound));

            var result = holiday.Adapt<GetHoliday>();

            return ResultT<GetHoliday>.Success(result);
        }
    }
}
