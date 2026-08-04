namespace Leave.Application.CQRS.Query.LeaveTypeQuey.GetOneLeaveType
{
    public class GetOneLeaveTypeQueryValidator :AbstractValidator<GetOneLeaveTypeQuery>
    {
        public GetOneLeaveTypeQueryValidator()
        {
            RuleFor(c => c.leaveTypeId)
                .NotEmpty();
        }
    }
}
