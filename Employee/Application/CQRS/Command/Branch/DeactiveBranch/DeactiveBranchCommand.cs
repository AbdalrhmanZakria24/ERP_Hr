namespace Employee.Application.CQRS.Command.Branch.DeactiveBranch
{
    public sealed record DeactiveBranchCommand(Guid BranchId) : IRequest<ResultT<Guid>>;
}
