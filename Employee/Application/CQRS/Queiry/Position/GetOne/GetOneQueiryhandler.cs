namespace Employee.Application.CQRS.Queiry.Position.GetOne
{
    public class GetOneQueiryhandler : IRequestHandler<GetOneQueiry, ResultT<GetPositionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetOneQueiryhandler(IUnitOfWork unitOfWork,ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<GetPositionDto>> Handle(GetOneQueiry request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUser.TenantId;

            var position = await _unitOfWork.Positionreposatory
                .GetOne(x=>x.PublicId == request.positionId &&
                x.TenantId == tenantId);

            if (position is null)   
                return ResultT<GetPositionDto>
                    .Failure(new Error("Position.NotFound", "Position not found", ErrorType.NotFound));

            var respone = position.Adapt<GetPositionDto>();

            return ResultT<GetPositionDto>.Success(respone);
        }
    }
}
