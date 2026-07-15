namespace Employee.Application.CQRS.Command.Branch.DeactiveBranch
{
    public class DeactiveBranchCommandHandler : IRequestHandler<DeactiveBranchCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public DeactiveBranchCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public async Task<ResultT<Guid>> Handle(DeactiveBranchCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var branch = await _unitOfWork.Branchreposatory
                .GetOne(c => c.PublicId == request.BranchId && c.TenantId == tenantId);

            if (branch is null)
                return ResultT<Guid>
                    .Failure(new Error("Deactivatebranch.NotFound", "Branch was not found", ErrorType.NotFound));

            if (!branch.IsActive)
                return ResultT<Guid>.Failure(new Error("branch.AlreadyInactive", "branch is already inactive.", ErrorType.Conflict));

            branch.Deactivate();

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(branch.PublicId);
        }
    }
}
