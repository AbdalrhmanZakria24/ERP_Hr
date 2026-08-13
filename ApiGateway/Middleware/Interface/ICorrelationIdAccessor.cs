namespace ApiGateway.Middleware.Interface
{
    public interface ICorrelationIdAccessor
    {
        string? CorrelationId { get; }
    }
}
