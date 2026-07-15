namespace Employee.Application.CQRS.Command.Position.DeactivatePosition
{
    public sealed record DeactivatePositionCommand(Guid PositionId) : IRequest<ResultT<Guid>>;
}
    