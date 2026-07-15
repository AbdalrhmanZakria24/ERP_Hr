namespace Employee.Application.CQRS.Command.Position.DeactivatePosition
{
    public class DeactivatePositionCommandValidator :AbstractValidator<DeactivatePositionCommand>
    {
        public DeactivatePositionCommandValidator()
        {

            RuleFor(c => c.PositionId)
                .NotEmpty();
        }
    }
}
