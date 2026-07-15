namespace Employee.Application.CQRS.Command.Position.CreatePositions
{
    public class CreatePositionCommandHandler : IRequestHandler<CreatePositionCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public CreatePositionCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public async Task<ResultT<Guid>> Handle(CreatePositionCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var Position = await _unitOfWork.Positionreposatory
                .GetOne(c => c.Name.ToLower() == request.name.ToLower() && c.TenantId == tenantId);

            if (Position is not null)
                return ResultT<Guid>.Failure(new Error("Position.AlreadyExists", "Position already exists", ErrorType.Conflict));

            var newPosition = new Domain.Entities.Position(
                request.name.Trim(),
                request.description?.Trim(),
                tenantId);

            await _unitOfWork.Positionreposatory.Create(newPosition);

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(newPosition.PublicId);
        }
    }
}
