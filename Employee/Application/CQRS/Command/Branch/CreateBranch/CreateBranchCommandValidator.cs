namespace Employee.Application.CQRS.Command.Branch.CreateBranch
{
    public class CreateBranchCommandValidator :AbstractValidator<CreateBranchCommand>
    {
        public CreateBranchCommandValidator()
        {
            RuleFor(c => c.name)
                .NotEmpty().WithMessage("Branch name is required.")
                .MaximumLength(100);

            RuleFor(c => c.description)
                .MaximumLength(1000);

            RuleFor(c => c.address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(100);
        }
    }
}
