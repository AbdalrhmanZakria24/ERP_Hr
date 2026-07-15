
namespace Employee.Application.CQRS.Command.Position.UpdatePositions
{
    public class UpdatePositionCommandHandler : IRequestHandler<UpdatePositionCommand, ResultT<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _userService;

        public UpdatePositionCommandHandler(IUnitOfWork unitOfWork,ICurrentUserService userService)
        {
            _unitOfWork = unitOfWork;
            _userService = userService;
        }
        public async Task<ResultT<Guid>> Handle(UpdatePositionCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _userService.TenantId;

            var Position = await _unitOfWork.Positionreposatory
                .GetOne(c=>c.PublicId == request.PositionId && c.TenantId == tenantId);

            if (Position is null)
                return ResultT<Guid>
                    .Failure(new Error("UpdatePosition.notValidTenantId", "Not Valid TenantId", ErrorType.NotFound));
            if (!string.IsNullOrWhiteSpace(request.name))
            {
                var exists = await _unitOfWork.Positionreposatory.GetOne(
                    c => c.PublicId != request.PositionId &&
                    c.TenantId == tenantId &&
                    c.Name.ToLower() == request.name.ToLower());

                if (exists is not null)
                {
                    return ResultT<Guid>.Failure(
                        new Error(
                            "Position.AlreadyExists",
                            "Position already exists",
                            ErrorType.Conflict));
                }

            }

            Position.Update(request.name, request.description);

            await _unitOfWork.CommmiteAsync();

            return ResultT<Guid>.Success(Position.PublicId);

        }

       
    }
}
