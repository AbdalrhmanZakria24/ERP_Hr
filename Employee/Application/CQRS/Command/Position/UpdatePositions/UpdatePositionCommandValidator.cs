namespace Employee.Application.CQRS.Command.Position.UpdatePositions
{
    public class UpdatePositionCommandValidator :AbstractValidator<UpdatePositionCommand>
    {
        public UpdatePositionCommandValidator()
        {
            RuleFor(c => c.name)
                .MaximumLength(500);

            RuleFor(c => c.description)
                .MaximumLength(1000);
        }
    }
}
