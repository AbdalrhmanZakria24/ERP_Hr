public sealed record UpdateDepartmentCommand(Guid DepartmentId,
    string? name,
    string? description) : IRequest<ResultT<Guid>>;