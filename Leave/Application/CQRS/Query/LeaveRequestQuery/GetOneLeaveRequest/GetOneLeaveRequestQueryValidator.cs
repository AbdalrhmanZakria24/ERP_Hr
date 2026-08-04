namespace Leave.Application.CQRS.Query.LeaveRequestQuery.GetOneLeaveRequest
{
    public class GetOneLeaveRequestQueryValidator:AbstractValidator<GetOneLeaveRequestQuery>
    {
        public GetOneLeaveRequestQueryValidator()
        {
            RuleFor(c => c.leaveRequestId)
                .NotEmpty();
        }
    }
}
