
    using System.Linq.Expressions;

    namespace Attendance.Application.CQRS.Query.ShiftAssignmentQuery.FilterAndPaginationShiftAssignment
    {
        public class FilterShiftAssignmentQueryHandler : BaseHandler, IRequestHandler<FilterShiftAssignmentQuery, ResultT<PagedResult<GetOneShiftAssignment>>>
        {
            public FilterShiftAssignmentQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
            {
            }
            public async Task<ResultT<PagedResult<GetOneShiftAssignment>>> Handle(FilterShiftAssignmentQuery request, CancellationToken cancellationToken)
            {
                #region Search
                var query = _unitOfWork.ShiftAssignmentReposatory.GetAsQueryable(
            include: new Expression<Func<Attendance.Domain.Entities.ShiftAssignment, object>>[]
            {
                x => x.Shift
            },
            Tracking: false);

                Expression<Func<Attendance.Domain.Entities.ShiftAssignment, bool>> filter = x =>
                    x.TenantId == TenantId &&
                    (request.EmployeeId == null || x.EmployeeId == request.EmployeeId) &&
                    (request.FromDate == null || x.FromDate >= request.FromDate) &&
                    (request.ToDate == null || x.ToDate <= request.ToDate) &&
                    (request.ShiftId == null || x.Shift.PublicId == request.ShiftId);


                query = query.Where(filter);
                #endregion
                #region Pagination

                var count = await query.CountAsync(cancellationToken);

                var PagesNumbers =(int)Math.Ceiling((double)count/request.PageSize);

                var result = await query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);
                #endregion

                var date = result.Adapt<IList<GetOneShiftAssignment>>();

                var response = new PagedResult<GetOneShiftAssignment>
                {
                    Data = date,
                    TotalCount = count,
                    TotalPages = PagesNumbers,
                    PageSize = request.PageSize,
                    CurrentPage = request.PageNumber
                };


                return ResultT<PagedResult<GetOneShiftAssignment>>.Success(response);
            }
        }
    }
