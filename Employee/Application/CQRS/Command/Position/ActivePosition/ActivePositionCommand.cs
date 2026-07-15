namespace Employee.Application.CQRS.Command.Position.ActivePosition
{
    public sealed record ActivePositionCommand(Guid PositionId) : IRequest<ResultT<Guid>>;
}
