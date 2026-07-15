namespace Employee.Application.CQRS.Command.Branch.UpdateBranch
{
    public sealed record UpdateBranchCommand(Guid BranchId,
    string? name,
    string? description,
    string? address) : IRequest<ResultT<Guid>>;
}
