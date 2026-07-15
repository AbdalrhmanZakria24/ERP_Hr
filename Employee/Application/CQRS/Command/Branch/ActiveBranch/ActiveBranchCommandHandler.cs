namespace Employee.Application.CQRS.Command.Branch.ActiveBranch
{
    public class ActiveBranchCommandHandler : IRequestHandler<ActiveBranchCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public ActiveBranchCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public  async Task<ResultT<Guid>> Handle(ActiveBranchCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var branch = await _unitOfWork.Branchreposatory
                .GetOne(c => c.PublicId == request.BranchId && c.TenantId == tenantId);

            if (branch is null)
                return ResultT<Guid>.Failure(new Error("Acitvebranch.notFound", "Branch is not found", ErrorType.NotFound));

            if (branch.IsActive)
                return ResultT<Guid>.Success(branch.PublicId);

            branch.Activate();

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(branch.PublicId);
        }
    }
}
