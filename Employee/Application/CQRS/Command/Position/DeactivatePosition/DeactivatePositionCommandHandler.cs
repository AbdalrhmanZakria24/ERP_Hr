namespace Employee.Application.CQRS.Command.Position.DeactivatePosition
{
    public class DeactivatePositionCommandHandler : IRequestHandler<DeactivatePositionCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public DeactivatePositionCommandHandler(IUnitOfWork unitOfWork,ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public async Task<ResultT<Guid>> Handle(DeactivatePositionCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var Position = await _unitOfWork.Positionreposatory
                .GetOne(c=>c.PublicId == request.PositionId && c.TenantId == tenantId);

            if (Position is null)
                return ResultT<Guid>
                    .Failure(new Error("DeactivatePosition.NotFound", "Position was not found", ErrorType.NotFound));

            if (!Position.IsActive)
                return ResultT<Guid>.Success(Position.PublicId);

            Position.Deactivate();

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(Position.PublicId);

        }
    }
}
