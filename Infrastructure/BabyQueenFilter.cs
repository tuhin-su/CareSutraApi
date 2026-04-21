using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace BabyQueen.Infrastructure
{
    /// <summary>
    /// Base class for all BabyQueen middleware (Endpoint Filters).
    /// Inherit from this to create custom logic that runs before or after a route.
    /// </summary>
    public abstract class BabyQueenFilter : IEndpointFilter
    {
        public virtual async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            return await ExecuteAsync(context, next);
        }

        protected abstract ValueTask<object?> ExecuteAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next);
    }
}
