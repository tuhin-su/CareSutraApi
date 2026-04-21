using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace BabyQueen.Infrastructure
{
    public abstract class RestHandler
    {
        private IHttpContextAccessor? _httpContextAccessor;

        protected IHttpContextAccessor HttpContextAccessor => 
            _httpContextAccessor ??= HttpContext?.RequestServices.GetRequiredService<IHttpContextAccessor>()!;

        public HttpContext? HttpContext { get; internal set; }

        protected ClaimsPrincipal? User => HttpContext?.User;

        protected string? UserId => User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        protected bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
    }
}
