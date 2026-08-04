namespace Leave.Application.CQRS.Query.LeaveApprovaQuery.GetOneLeaveApprova
{
    public class GetOneLeaveApprovaQueryValidatorL:AbstractValidator<GetOneLeaveApprovaQuery>
    {
        public GetOneLeaveApprovaQueryValidatorL()
        {
            RuleFor(c => c.leaveApprovaId)
                .NotEmpty();
        }
    }
}
