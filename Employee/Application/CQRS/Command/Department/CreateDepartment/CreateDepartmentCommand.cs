public sealed record CreateDepartmentCommand(
    string name,
    string? description) : IRequest<ResultT<Guid>>;