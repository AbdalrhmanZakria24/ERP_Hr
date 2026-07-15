namespace Employee.Application.CQRS.Command.Position.CreatePositions
{
    public class CreatePositionCommandValidator :AbstractValidator<CreatePositionCommand>
    {
        public CreatePositionCommandValidator()
        {
            RuleFor(c => c.name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(c => c.description)
                .MaximumLength(1000);
        }
    }
}
