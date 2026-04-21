using System.Security.Claims;
using BabyQueen.BAL.Interfaces;
using BabyQueen.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace BabyQueen.Middleware
{
    public class PermissionGuard : BabyQueenFilter
    {
        protected override async ValueTask<object?> ExecuteAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var endpoint = context.HttpContext.GetEndpoint();
            var permissionAttr = endpoint?.Metadata.GetMetadata<RequiredPermissionAttribute>();

            if (permissionAttr == null)
            {
                // No permission required, proceed
                return await next(context);
            }

            var user = context.HttpContext.User;
            if (user?.Identity == null || !user.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            // Get organizationId from route or query if available
            Guid? organizationId = null;
            if (context.HttpContext.Request.RouteValues.TryGetValue("organizationId", out var orgIdRoute) && Guid.TryParse(orgIdRoute?.ToString(), out var parsedOrgIdRoute))
            {
                organizationId = parsedOrgIdRoute;
            }
            else if (context.HttpContext.Request.Query.TryGetValue("organizationId", out var orgIdQuery) && Guid.TryParse(orgIdQuery.ToString(), out var parsedOrgIdQuery))
            {
                organizationId = parsedOrgIdQuery;
            }

            var permissionService = context.HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            var hasPermission = await permissionService.HasPermissionAsync(userId, permissionAttr.Module, permissionAttr.Action, organizationId);

            if (!hasPermission)
            {
                Console.WriteLine($"[PermissionGuard] Access denied for user {userId} to {permissionAttr.Module}:{permissionAttr.Action}");
                return Results.Json(new { Error = "Forbidden", Message = $"You do not have permission to perform this action ({permissionAttr.Module}:{permissionAttr.Action})" }, statusCode: 403);
            }

            return await next(context);
        }
    }
}
