namespace Employee.Application.CQRS.Command.Branch.UpdateBranch
{
    public class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public UpdateBranchCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public async Task<ResultT<Guid>> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var branch = await _unitOfWork.Branchreposatory
                .GetOne(c => c.PublicId == request.BranchId && c.TenantId == tenantId);

            if (branch is null)
                return ResultT<Guid>
                    .Failure(new Error("Updatebranch.notValidTenantId", "Not Valid TenantId", ErrorType.NotFound));

            var exists = await _unitOfWork.Branchreposatory.GetOne(c =>
            c.PublicId != request.BranchId &&
            c.TenantId == tenantId &&
            c.Name.ToLower() == request.name.ToLower() &&
            c.Address.ToLower() == request.address.ToLower());

            if (exists is not null)
            {
                return ResultT<Guid>.Failure(
                    new Error(
                        "Branch.AlreadyExists",
                        "Branch already exists",
                        ErrorType.Conflict));
            }

            branch.Update(request.name, request.description,request.address);

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(branch.PublicId);
        }
    }
}
