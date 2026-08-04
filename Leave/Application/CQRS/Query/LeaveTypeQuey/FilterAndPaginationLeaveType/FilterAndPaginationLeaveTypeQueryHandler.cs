namespace Leave.Application.CQRS.Query.LeaveTypeQuey.FilterAndPaginationLeaveType
{
    public class FilterAndPaginationLeaveTypeQueryHandler : BaseHandler,IRequestHandler<FilterAndPaginationLeaveTypeQuery, ResultT<PageResult<GetLeaveType>>>
    {
        public FilterAndPaginationLeaveTypeQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<PageResult<GetLeaveType>>> Handle(FilterAndPaginationLeaveTypeQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<LeaveType, bool>> filter;

            filter = x => (x.TenantId == TenantId)&&
            (string.IsNullOrEmpty(request.name) || x.Name.Contains(request.name.Trim()))&&
            (request.MaxDefaultDays == null || x.DefaultDays <= request.MaxDefaultDays)&&
            (request.MinDefaultDays == null || x.DefaultDays >= request.MinDefaultDays)&&
            (request.IsPaid == null || x.IsPaid == request.IsPaid)&&
            (request.RequiresApproval == null || x.RequiresApproval == request.RequiresApproval)&&
            (request.IsActive == null || x.IsActive == request.IsActive);

            var leaveType = _unitOfWork.LeaveTypeReposatory.GetAsQueryable(filter);

            var count = await leaveType.CountAsync(cancellationToken);

            var totalPage = (int)Math.Ceiling((double)count / request.PageSize);

            leaveType = leaveType.OrderByDescending(x=>x.CreatedOnUtc);

            var result = await leaveType
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var leaveTypes = result.Adapt<IReadOnlyList<GetLeaveType>>();

            var response = new PageResult<GetLeaveType>
            {
                data = leaveTypes,
                CurrentPage = request.Page,
                TotalPage = totalPage,
                TotalCount = count,
                PageSize = request.PageSize,
            };

            return ResultT<PageResult<GetLeaveType>>.Success(response);
        }
    }
}
