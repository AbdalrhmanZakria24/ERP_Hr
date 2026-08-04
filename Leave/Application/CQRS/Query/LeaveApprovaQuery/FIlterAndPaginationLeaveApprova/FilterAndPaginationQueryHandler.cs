namespace Leave.Application.CQRS.Query.LeaveApprovaQuery.FIlterAndPaginationLeaveApprova
{
    public class FilterAndPaginationQueryHandler : BaseHandler, IRequestHandler<FilterAndPaginationQuery, ResultT<PageResult<GetLeaveApprova>>>
    {
        public FilterAndPaginationQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<PageResult<GetLeaveApprova>>> Handle(FilterAndPaginationQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<LeaveApprovalHistory, bool>> filter =
               x => x.TenantId == TenantId &&
               (string.IsNullOrEmpty(request.actionBy) || x.ActionBy == request.actionBy) &&
               (request.Status == null || x.Status == request.Status)&&
               (request.MinactionDate ==null || x.ActionDate >= request.MinactionDate)&&
               (request.MaxactionDate == null || x.ActionDate <= request.MaxactionDate);

            var query = _unitOfWork.LeaveApprovalHistoryReposatory
                .GetAsQueryable(filter, [c=>c.LeaveRequest]);

            var countAsync = await query.CountAsync(cancellationToken);

            var totalPage = (int)Math.Ceiling((double)countAsync / request.PageSize);

            var result =  await query
                .OrderByDescending(c=>c.CreatedOnUtc)
                .Skip((request.Page -1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var data = result.Adapt<IReadOnlyList<GetLeaveApprova>>();

            var response = new PageResult<GetLeaveApprova>
            {
                data = data,
                TotalCount = countAsync,
                TotalPage = totalPage,
                CurrentPage = request.Page,
                PageSize = request.PageSize,
            };

            return ResultT<PageResult<GetLeaveApprova>>.Success(response);
        }
    }
}
