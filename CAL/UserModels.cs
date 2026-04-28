using BabyQueen.Infrastructure;
using Google.FlatBuffers;
using BabyQueen.CAL.FBS;

namespace BabyQueen.CAL
{
    public record RegisterRequest(string Email, string Password, string Username);
    public record LoginRequest(string Email, string Password);

    public class AuthResponse : BabyQueenSerializableBase
    {
        public string Token { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public AuthResponse(string token, string username, string email)
        {
            Token = token;
            Username = username;
            Email = email;
        }

        public override byte[] Serialize()
        {
            var builder = new FlatBufferBuilder(1024);
            var tokenOffset = builder.CreateString(Token ?? "");
            var usernameOffset = builder.CreateString(Username ?? "");
            var emailOffset = builder.CreateString(Email ?? "");

            BabyQueen.CAL.FBS.AuthResponse.StartAuthResponse(builder);
            BabyQueen.CAL.FBS.AuthResponse.AddToken(builder, tokenOffset);
            BabyQueen.CAL.FBS.AuthResponse.AddUsername(builder, usernameOffset);
            BabyQueen.CAL.FBS.AuthResponse.AddEmail(builder, emailOffset);
            
            var offset = BabyQueen.CAL.FBS.AuthResponse.EndAuthResponse(builder);
            builder.Finish(offset.Value);
            return builder.SizedByteArray();
        }
    }

    public class UserProfile : BabyQueenSerializableBase
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public UserProfile(string username, string email, string role)
        {
            Username = username;
            Email = email;
            Role = role;
        }

        public override byte[] Serialize()
        {
            var builder = new FlatBufferBuilder(1024);
            var usernameOffset = builder.CreateString(Username ?? "");
            var emailOffset = builder.CreateString(Email ?? "");
            var roleOffset = builder.CreateString(Role ?? "");

            BabyQueen.CAL.FBS.UserProfile.StartUserProfile(builder);
            BabyQueen.CAL.FBS.UserProfile.AddUsername(builder, usernameOffset);
            BabyQueen.CAL.FBS.UserProfile.AddEmail(builder, emailOffset);
            BabyQueen.CAL.FBS.UserProfile.AddRole(builder, roleOffset);
            
            var offset = BabyQueen.CAL.FBS.UserProfile.EndUserProfile(builder);
            builder.Finish(offset.Value);
            return builder.SizedByteArray();
        }
    }
}
