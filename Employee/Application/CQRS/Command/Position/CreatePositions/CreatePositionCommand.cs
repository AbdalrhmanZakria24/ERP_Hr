namespace Employee.Application.CQRS.Command.Position.CreatePositions
{
    public sealed record CreatePositionCommand(
    string name,
    string? description) : IRequest<ResultT<Guid>>;
}
