namespace Leave.Application.CQRS.Query.LeaveBalcnceQuery.FilterAndPaginationLeaveBalance
{
    public class FilterAndPaginationLeaveBalanceQueryHandler : BaseHandler,IRequestHandler<FilterAndPaginationLeaveBalanceQuery, ResultT<PageResult<GetLeaveBalance>>>
    {
        public FilterAndPaginationLeaveBalanceQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<PageResult<GetLeaveBalance>>> Handle(FilterAndPaginationLeaveBalanceQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<LeaveBalance, bool>> filter = x =>
            (x.TenantId == TenantId)&&
            (request.LeaveTypeId == null || x.LeaveType.PublicId == request.LeaveTypeId) &&
            (request.MaxUsedDays == null || x.UsedDays <= request.MaxUsedDays) &&
            (request.MinUsedDays == null || x.UsedDays >= request.MinUsedDays) &&
            (request.MaxRemainingDays == null || x.RemainingDays <= request.MaxRemainingDays) &&
            (request.MinRemainingDays == null || x.RemainingDays >= request.MinRemainingDays) &&
            (request.Year == null || x.Year == request.Year);

            var query = _unitOfWork.LeaveBalanceReposatory.GetAsQueryable(filter,
                [x => x.LeaveType]);

            var countAsync = await query.CountAsync(cancellationToken);

            var totalPages = (int)Math.Ceiling((double)countAsync / request.pageSize);

            var result = await query
                .OrderByDescending(c=>c.CreatedOnUtc)
                .Skip((request.page -1) * request.pageSize)
                .Take(request.pageSize)
                .ToListAsync(cancellationToken);

            var data = result.Adapt<IReadOnlyList<GetLeaveBalance>>();

            var response = new PageResult<GetLeaveBalance>
            {
                data = data,
                TotalCount = countAsync,
                TotalPage = totalPages,
                CurrentPage = request.page
            };

            return ResultT<PageResult<GetLeaveBalance>>.Success(response);
        }
    }
}
