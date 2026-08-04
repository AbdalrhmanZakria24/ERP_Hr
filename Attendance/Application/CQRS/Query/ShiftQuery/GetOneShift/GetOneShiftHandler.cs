namespace Attendance.Application.CQRS.Query.ShiftQuery.GetOneShift
{
    public class GetOneShiftHandler : BaseHandler, IRequestHandler<GetOneShiftQuery, ResultT<DTOS.GetShift.GetOneShift>>
    {
        public GetOneShiftHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork):base(currentUser,unitOfWork)
        {
        }
        public async Task<ResultT<DTOS.GetShift.GetOneShift>> Handle(GetOneShiftQuery request, CancellationToken cancellationToken)
        {
            var shift = await _unitOfWork.ShiftReposatory
                .GetOne(x=>x.PublicId == request.shiftId && x.TenantId == TenantId);

            if (shift is null)
                return ResultT<DTOS.GetShift.GetOneShift>
                    .Failure(new Error("Shift.NotFound", "The requested shift was not found.", ErrorType.NotFound));
            var result = shift.Adapt<DTOS.GetShift.GetOneShift>();

            return ResultT<DTOS.GetShift.GetOneShift>.Success(result);

        }
    }
}
