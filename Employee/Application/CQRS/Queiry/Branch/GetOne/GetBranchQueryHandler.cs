namespace Employee.Application.CQRS.Queiry.Branch.GetOne
{
    public class GetBranchQueryHandler : IRequestHandler<GetBranchQuery, ResultT<GetBranchDTO>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetBranchQueryHandler(IUnitOfWork unitOfWork,ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<GetBranchDTO>> Handle(GetBranchQuery request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUser.TenantId;

            var branch = await _unitOfWork.Branchreposatory.GetOne(x=>x.TenantId ==  tenantId);

            if (branch is null)
                return ResultT<GetBranchDTO>.Failure(new Error("Branch.notFound", "Branch not found", ErrorType.NotFound));

            var response = branch.Adapt<GetBranchDTO>();
            return ResultT<GetBranchDTO>.Success(response);
        }
    }
}
