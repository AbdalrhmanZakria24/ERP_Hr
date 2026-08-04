using Microsoft.AspNetCore.Mvc;

namespace Leave.Application.CQRS.Query.LeaveRequestQuery.GetOneLeaveRequest
{
    public class GetOneLeaveRequestQueryHandler : BaseHandler,IRequestHandler<GetOneLeaveRequestQuery, ResultT<GetLeaveRequest>>
    {
        public GetOneLeaveRequestQueryHandler(ICurrentUser currentUser, IUnitOfWork unitOfWork) : base(currentUser, unitOfWork)
        {
        }

        public async Task<ResultT<GetLeaveRequest>> Handle(GetOneLeaveRequestQuery request, CancellationToken cancellationToken)
        {
            var leaveRequest = await _unitOfWork.LeaveRequestreposatory
                .GetOne(x=>x.TenantId == TenantId &&
                x.PublicId == request.leaveRequestId);

            if (leaveRequest is null)
                return ResultT<GetLeaveRequest>.Failure(new Error("LeaveRequest.Notfound",
                    "Not found leave request",ErrorType.NotFound));

            var result = leaveRequest.Adapt<GetLeaveRequest>();

            return ResultT<GetLeaveRequest>.Success(result);
        }
    }
}
