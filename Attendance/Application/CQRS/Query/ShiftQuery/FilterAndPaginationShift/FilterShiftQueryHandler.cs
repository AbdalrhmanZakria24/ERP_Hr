
using System.Linq.Expressions;

namespace Shift.Application.CQRS.Query.ShiftQuery.FilterAndPaginationShift
{
    public class FilterShiftAssignmentQueryHandler : BaseHandler, IRequestHandler<FilterShiftQuery, ResultT<PagedResult<GetOneShift>>>
    {
        public FilterShiftAssignmentQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<PagedResult<GetOneShift>>> Handle(FilterShiftQuery request, CancellationToken cancellationToken)
        {
            #region Search
            Expression<Func<Attendance.Domain.Entities.Shift, bool>> filter = x =>
                x.TenantId == TenantId &&
                (string.IsNullOrWhiteSpace(request.Name) || x.Name.Contains(request.Name)) &&
                (request.StartTime == null || x.StartTime >= request.StartTime) &&
                (request.EndTime == null || x.EndTime <= request.EndTime) &&
                (request.IsActive == null || x.IsActive == request.IsActive) &&
                (request.IsNightShift == null || x.IsNightShift == request.IsNightShift) &&
                (request.MinBreakMinutes == null || x.BreakMinutes >= request.MinBreakMinutes) &&
                (request.MaxBreakMinutes == null || x.BreakMinutes <= request.MaxBreakMinutes) &&
                (request.MinGracePeriodMinutes == null || x.GracePeriodMinutes >= request.MinGracePeriodMinutes) &&
                (request.MaxGracePeriodMinutes == null || x.GracePeriodMinutes <= request.MaxGracePeriodMinutes);

            var shifts = _unitOfWork.ShiftReposatory
                .GetAsQueryable(x => x.TenantId == TenantId, Tracking: false)
                .Where(filter);
            #endregion
            #region Pagination

            var count = await shifts.CountAsync(cancellationToken);

            var PagesNumbers =(int)Math.Ceiling((double)count/request.PageSize);

            var result = await shifts
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);
            #endregion

            var date = result.Adapt<IList<GetOneShift>>();

            var response = new PagedResult<GetOneShift>
            {
                Data = date,
                TotalCount = count,
                TotalPages = PagesNumbers,
                PageSize = request.PageSize,
                CurrentPage = request.PageNumber
            };


            return ResultT<PagedResult<GetOneShift>>.Success(response);
        }
    }
}
