namespace Employee.Application.CQRS.Command.Branch.ActiveBranch
{
    public sealed record ActiveBranchCommand(Guid BranchId) : IRequest<ResultT<Guid>>;
}
