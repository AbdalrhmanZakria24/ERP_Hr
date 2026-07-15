namespace Employee.Application.CQRS.Command.Branch.CreateBranch
{
    public class CreateBranchCommandHandler :IRequestHandler<CreateBranchCommand,ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public CreateBranchCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public async Task<ResultT<Guid>> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var branch = await _unitOfWork.Branchreposatory
                .GetOne(c => c.Name.Trim().ToLower()==request.name.Trim().ToLower() &&
                c.TenantId == tenantId &&
                c.Address.Trim().ToLower() == request.address.Trim().ToLower());
                
            if (branch is not null)
                return ResultT<Guid>.Failure(new Error("branch.AlreadyExists", "branch already exists", ErrorType.Conflict));

            var newbranch = new Domain.Entities.Branch(
                request.name.Trim(),
                request.description,
                request.address,
                tenantId);

            await _unitOfWork.Branchreposatory.Create(newbranch);

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(newbranch.PublicId);
        }
    }
}
