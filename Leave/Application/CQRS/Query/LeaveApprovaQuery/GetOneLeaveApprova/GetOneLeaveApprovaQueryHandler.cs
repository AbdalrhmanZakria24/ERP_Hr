namespace Leave.Application.CQRS.Query.LeaveApprovaQuery.GetOneLeaveApprova
{
    public class GetOneLeaveApprovaQueryHandler : BaseHandler,IRequestHandler<GetOneLeaveApprovaQuery, ResultT<GetLeaveApprova>>
    {
        public GetOneLeaveApprovaQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<GetLeaveApprova>> Handle(GetOneLeaveApprovaQuery request, CancellationToken cancellationToken)
        {
            var leaveApprova = await _unitOfWork.LeaveApprovalHistoryReposatory
                .GetOne(x => x.TenantId == TenantId &&
                x.PublicId == request.leaveApprovaId, [x => x.LeaveRequest]);

            if (leaveApprova is null)
                return ResultT<GetLeaveApprova>.Failure(new Error("LeaveApprova.Notfound",
                    "Not found leave approva history", ErrorType.NotFound));

            var result = leaveApprova.Adapt<GetLeaveApprova>();

            return ResultT<GetLeaveApprova>.Success(result);
        }
    }
}
