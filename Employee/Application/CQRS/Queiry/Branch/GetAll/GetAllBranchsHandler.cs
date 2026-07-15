namespace Employee.Application.CQRS.Queiry.Branch.GetAll
{
    public class GetAllBranchsHandler : IRequestHandler<GetAllBranchsQueiry, ResultT<IList<GetBranchDTO>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetAllBranchsHandler(IUnitOfWork unitOfWork,ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<IList<GetBranchDTO>>> Handle(GetAllBranchsQueiry request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUser.TenantId;

            var branchs = await _unitOfWork.Branchreposatory.GetAsEnumerable(c=>c.TenantId == tenantId);

            var list = branchs.Adapt<IList<GetBranchDTO>>();

            return ResultT<IList<GetBranchDTO>>.Success(list);

        }
    }
}
