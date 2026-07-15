namespace Employee.Application.CQRS.Queiry.Position.GetAll
{
    public sealed record GetPositionQueiry() : IRequest<ResultT<IList<GetPositionDto>>>;
}
