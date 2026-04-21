namespace BabyQueen.CAL
{
    public record RegisterRequest(string Email, string Password, string Username);
    public record LoginRequest(string Email, string Password);
    public record AuthResponse(string Token, string Username, string Email);
    public record UserProfile(string Username, string Email, string Role);
}
