using BabyQueen.CAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using BabyQueen.BAL.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace BabyQueen.Router
{
    [Path("/auth")]
    public class AuthHandler : RestHandler
    {
        private readonly IUserService _userService;

        public AuthHandler(IUserService userService)
        {
            _userService = userService;
        }

        [Post("register")]
        public async Task<AuthResponse> Register(RegisterRequest request)
        {
            return await _userService.RegisterAsync(request);
        }

        [Post("login")]
        public async Task<AuthResponse> Login(LoginRequest request)
        {
            return await _userService.LoginAsync(request);
        }

        [Get("me")]
        [UseMiddleware(typeof(AuthGuard))]
        public async Task<UserProfile> GetMe()
        {
            if (UserId == null) throw new UnauthorizedAccessException();
            
            var guid = Guid.Parse(UserId);
            return await _userService.GetProfileAsync(guid);
        }
    }
}
