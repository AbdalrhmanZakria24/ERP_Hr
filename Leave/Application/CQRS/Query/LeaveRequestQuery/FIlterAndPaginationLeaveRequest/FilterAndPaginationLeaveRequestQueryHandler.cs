namespace Leave.Application.CQRS.Query.LeaveRequestQuery.FIlterAndPaginationLeaveRequest
{
    public class FilterAndPaginationLeaveRequestQueryHandler : BaseHandler, IRequestHandler<FilterAndPaginationLeaveRequestQuery, ResultT<PageResult<GetLeaveRequest>>>
    {
        public FilterAndPaginationLeaveRequestQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<PageResult<GetLeaveRequest>>> Handle(FilterAndPaginationLeaveRequestQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<LeaveRequest, bool>> filter;

            filter = x => (x.TenantId == TenantId) &&
            (request.LeaveTypeId == null || x.LeaveType.PublicId== request.LeaveTypeId) &&
            (request.StartDate == null || x.StartDate >= request.StartDate) &&
            (request.EndDate == null || x.EndDate <= request.EndDate) &&
            (request.MaxNumberOfDays == null || x.NumberOfDays <= request.MaxNumberOfDays) &&
            (request.MinNumberOfDays == null || x.NumberOfDays >= request.MinNumberOfDays) &&
            (request.Status == null || x.Status == request.Status) &&
            (request.ApprovedBy == null || x.ApprovedBy!.Contains (request.ApprovedBy));

            var data = _unitOfWork.LeaveRequestreposatory.GetAsQueryable(filter, 
                include: new Expression<Func<LeaveRequest, object>>[]
                {
                    x => x.LeaveType
                });

            var totalCount = await data.CountAsync(cancellationToken);

            var totalPage = (int)Math.Ceiling((double)totalCount / request.pageSize);

            data = data.OrderByDescending(x => x.CreatedOnUtc);

            var result = await data
                .Skip((request.page - 1) * request.pageSize)
                .Take(request.pageSize)
                .ToListAsync(cancellationToken);

            var levarRequest = result.Adapt<IReadOnlyList<GetLeaveRequest>>();

            var response = new PageResult<GetLeaveRequest>
            {
                data = levarRequest,
                CurrentPage = request.page,
                TotalPage = totalPage,
                TotalCount = totalCount,
                PageSize = request.pageSize,
            };

            return ResultT<PageResult<GetLeaveRequest>>.Success(response);
        }
    }
}
