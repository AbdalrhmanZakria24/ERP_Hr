namespace Employee.Application.CQRS.Command.Position.UpdatePositions
{
   public sealed record UpdatePositionCommand(Guid PositionId,
    string? name,
    string? description) : IRequest<ResultT<Guid>>;
}
