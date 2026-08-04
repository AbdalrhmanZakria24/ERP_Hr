using System.Linq.Expressions;

namespace Attendance.Application.CQRS.Query.HolidayQuery.FilterAndPaginationHoliday
{
    public class FilterAndPaginationHolidayQueryHandler : BaseHandler, IRequestHandler<FilterAndPaginationHolidayQuery, ResultT<PagedResult<GetHoliday>>>
    {
        public FilterAndPaginationHolidayQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }
        public async Task<ResultT<PagedResult<GetHoliday>>> Handle(FilterAndPaginationHolidayQuery request, CancellationToken cancellationToken)
        {
            #region Search
            Expression<Func<Holiday, bool>> filter;
            filter = x =>
                x.TenantId == TenantId &&
                (string.IsNullOrEmpty(request.name) || x.Name.Contains(request.name.Trim())) &&
                (request.date == null || x.Date == request.date) &&
                (request.Maxdate == null || x.Date <= request.Maxdate) &&
                (request.Mindate == null || x.Date >= request.Mindate) &&
                (request.isRecurring == null || x.IsRecurring == request.isRecurring) &&
                (request.isActive == null || x.IsActive == request.isActive) &&
                (request.isPaid == null || x.IsPaid == request.isPaid);

            var query =  _unitOfWork.HolidayReposatory
                .GetAsQueryable(filter);
            #endregion
            #region Pagination

            var count = await query.CountAsync(cancellationToken);
            var totalPage = (int)(Math.Ceiling((double)count / request.PageSize));

            query = query.OrderBy(x => x.Date);

            var result = await query
                .Skip((request.Page -1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);
            #endregion

            var data = result.Adapt<IList<GetHoliday>>();

            var response = new PagedResult<GetHoliday>
            {
                Data = data,
                CurrentPage = request.Page,
                PageSize = request.PageSize,
                TotalCount = count,
                TotalPages = totalPage
            };

            return ResultT<PagedResult<GetHoliday>>.Success(response);
        }
    }
}
