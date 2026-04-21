using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using BabyQueen.Infrastructure;

namespace BabyQueen.Middleware
{
    /// <summary>
    /// A professional AuthGuard that ensures only authenticated users can access the route.
    /// Returns 401 Unauthorized if the user is not authenticated.
    /// </summary>
    public class AuthGuard : BabyQueenFilter
    {
        protected override async ValueTask<object?> ExecuteAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var user = context.HttpContext.User;

            if (user?.Identity == null || !user.Identity.IsAuthenticated)
            {
                Console.WriteLine($"[AuthGuard] Blocked unauthorized access to {context.HttpContext.Request.Path}");
                return Results.Unauthorized();
            }

            Console.WriteLine($"[AuthGuard] Access granted to {user.Identity.Name} for {context.HttpContext.Request.Path}");
            
            // User is authenticated, proceed to the next step (logic or next filter)
            return await next(context);
        }
    }
}
