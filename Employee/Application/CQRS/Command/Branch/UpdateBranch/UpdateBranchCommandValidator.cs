namespace Employee.Application.CQRS.Command.Branch.UpdateBranch
{
    public class UpdateBranchCommandValidator :AbstractValidator<UpdateBranchCommand>
    {
        public UpdateBranchCommandValidator()
        {
            RuleFor(c => c.name)
              .MaximumLength(100);

            RuleFor(c => c.address)
              .MaximumLength(100);

            RuleFor(c => c.description)
                .MaximumLength(1000);
        }
    }
}
