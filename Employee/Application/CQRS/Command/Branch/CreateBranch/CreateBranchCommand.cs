namespace Employee.Application.CQRS.Command.Branch.CreateBranch
{
    public sealed record CreateBranchCommand(string name,
    string? description,
    string address) : IRequest<ResultT<Guid>>;
}
