using BabyQueen.CAL;
using System.Threading.Tasks;

namespace BabyQueen.BAL.Interfaces
{
    public interface IUserService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<UserProfile> GetProfileAsync(Guid userId);
    }
}
