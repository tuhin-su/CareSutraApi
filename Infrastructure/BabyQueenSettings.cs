namespace BabyQueen.Infrastructure
{
    public class BabyQueenSettings
    {
        public ConnectionStringsSettings ConnectionStrings { get; set; } = new();
        public JwtSettings Jwt { get; set; } = new();
    }

    public class ConnectionStringsSettings
    {
        public string DefaultConnection { get; set; } = string.Empty;
    }

    public class JwtSettings
    {
        public string Secret { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
    }
}
