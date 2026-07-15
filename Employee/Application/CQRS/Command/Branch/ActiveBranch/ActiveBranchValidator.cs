namespace Employee.Application.CQRS.Command.Branch.ActiveBranch
{
    public class ActiveBranchValidator :AbstractValidator<ActiveBranchCommand>
    {
        public ActiveBranchValidator()
        {
            RuleFor(c => c.BranchId)
               .NotEmpty();
        }
    }
}
