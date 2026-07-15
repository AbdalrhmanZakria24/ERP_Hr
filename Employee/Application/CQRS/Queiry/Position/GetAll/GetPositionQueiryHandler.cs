namespace Employee.Application.CQRS.Queiry.Position.GetAll
{
    public class GetPositionQueiryHandler : IRequestHandler<GetPositionQueiry, ResultT<IList<GetPositionDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUser;

        public GetPositionQueiryHandler(IUnitOfWork unitOfWork,ICurrentUserService currentUser)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
        }
        public async Task<ResultT<IList<GetPositionDto>>> Handle(GetPositionQueiry request, CancellationToken cancellationToken)
        {
            var tenantId = _currentUser.TenantId;

            var positions = await _unitOfWork.Positionreposatory
                .GetAsEnumerable(x=>x.TenantId == tenantId);

            var listdPosition = positions.Adapt<IList<GetPositionDto>>();

            return ResultT<IList<GetPositionDto>>.Success(listdPosition);
        }
    }
}
