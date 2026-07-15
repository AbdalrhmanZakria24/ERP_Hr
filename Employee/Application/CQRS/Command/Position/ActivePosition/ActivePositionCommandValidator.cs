namespace Employee.Application.CQRS.Command.Position.ActivePosition
{
    public class ActivePositionCommandValidator : AbstractValidator<ActivePositionCommand>
    {
        public ActivePositionCommandValidator()
        {
            RuleFor(c => c.PositionId)
                .NotEmpty();
        }
    }
}
