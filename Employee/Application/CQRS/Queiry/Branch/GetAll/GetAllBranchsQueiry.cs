namespace Employee.Application.CQRS.Queiry.Branch.GetAll
{
    public sealed record GetAllBranchsQueiry() : IRequest<ResultT<IList<GetBranchDTO>>>;
}
