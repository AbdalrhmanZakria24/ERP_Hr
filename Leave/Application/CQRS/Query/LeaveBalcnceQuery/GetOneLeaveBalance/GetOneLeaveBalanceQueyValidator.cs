namespace Leave.Application.CQRS.Query.LeaveBalcnceQuery.GetOneLeaveBalance
{
    public class GetOneLeaveBalanceQueyValidator:AbstractValidator<GetOneLeaveBalanceQuey>
    {
        public GetOneLeaveBalanceQueyValidator()
        {
            RuleFor(c => c.leaveBalanceId)
                .NotEmpty();
        }
    }
}
