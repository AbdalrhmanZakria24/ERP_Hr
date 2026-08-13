using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace ApiGateway.Middleware
{
    public class CorrelationIdTransform : ITransformProvider
    {
        private const string HeaderName = "X-Correlation-ID";

        public void Apply(TransformBuilderContext context)
        {
            context.AddRequestTransform(transformContext =>
            {
                if (transformContext.HttpContext.Items.TryGetValue(
                        HeaderName,
                        out var correlationId))
                {
                    transformContext.ProxyRequest.Headers.Remove(HeaderName);

                    transformContext.ProxyRequest.Headers.TryAddWithoutValidation(
                        HeaderName,
                        correlationId?.ToString());
                }

                return ValueTask.CompletedTask;
            });
        }

        public void ValidateCluster(TransformClusterValidationContext context)
        {
        }

        public void ValidateRoute(TransformRouteValidationContext context)
        {
        }
    }
}
