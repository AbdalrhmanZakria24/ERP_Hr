namespace Employee.Application.CQRS.Command.Branch.DeactiveBranch
{
    public class DeactiveBranchCommandValidator :AbstractValidator<DeactiveBranchCommand>
    {
        public DeactiveBranchCommandValidator()
        {
            RuleFor(c => c.BranchId)
               .NotEmpty();
        }
    }
}
