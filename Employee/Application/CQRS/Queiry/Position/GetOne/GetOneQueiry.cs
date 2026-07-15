namespace Employee.Application.CQRS.Queiry.Position.GetOne
{
    public sealed record GetOneQueiry(Guid positionId) : IRequest<ResultT<GetPositionDto>>;
}
