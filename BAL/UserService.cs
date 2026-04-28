using BabyQueen.CAL;
using BabyQueen.CAL.Interfaces;
using BabyQueen.BAL.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BabyQueen.BAL
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICacheService _cacheService;
        private readonly IConfiguration _config;

        public UserService(IUserRepository userRepository, ICacheService cacheService, IConfiguration config)
        {
            _userRepository = userRepository;
            _cacheService = cacheService;
            _config = config;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                PasswordHash = request.Password,
                Name = request.Username // Fallback for Name
            };

            await _userRepository.AddAsync(user);
            
            var token = GenerateJwtToken(user);
            return new AuthResponse(token, user.Username, user.Email);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            
            if (user == null || user.PasswordHash != request.Password)
            {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            var token = GenerateJwtToken(user);
            return new AuthResponse(token, user.Username, user.Email);
        }

        public async Task<UserProfile> GetProfileAsync(Guid userId)
        {
            var cacheKey = $"user_profile_{userId}";
            
            var cachedProfile = await _cacheService.GetAsync<UserProfile>(cacheKey);
            if (cachedProfile != null)
            {
                return cachedProfile;
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) throw new KeyNotFoundException("User not found.");

            var profile = new UserProfile(user.Username, user.Email, user.Role);

            await _cacheService.SetAsync(cacheKey, profile, TimeSpan.FromMinutes(5));
            
            return profile;
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new System.Security.Claims.Claim(ClaimTypes.Name, user.Username),
                new System.Security.Claims.Claim(ClaimTypes.Email, user.Email),
                new System.Security.Claims.Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
