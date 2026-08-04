namespace Leave.Application.CQRS.Query.LeaveTypeQuey.GetOneLeaveType
{
    public class GetOneLeaveTypeQueryHandler : BaseHandler, IRequestHandler<GetOneLeaveTypeQuery, ResultT<GetLeaveType>>
    {
        public GetOneLeaveTypeQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<GetLeaveType>> Handle(GetOneLeaveTypeQuery request, CancellationToken cancellationToken)
        {
            var leaveType = await _unitOfWork.LeaveTypeReposatory
                .GetOne(c=> c.TenantId == TenantId &&
                c.PublicId == request.leaveTypeId);

            if (leaveType is null)
                return ResultT<GetLeaveType>.Failure(new Error("LeaveType.notFound",
                    "Leave type not found",ErrorType.NotFound));

            var result = leaveType.Adapt<GetLeaveType>();

            return ResultT<GetLeaveType>.Success(result);
        }
    }
}
