using System;
using BabyQueen.Infrastructure;
using Google.FlatBuffers;
using BabyQueen.CAL.FBS;

namespace BabyQueen.CAL
{
    public class User : BabyQueenSerializableBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public override byte[] Serialize()
        {
            var builder = new FlatBufferBuilder(1024);
            
            var idOffset = builder.CreateString(Id.ToString());
            var nameOffset = builder.CreateString(Name ?? "");
            var usernameOffset = builder.CreateString(Username ?? "");
            var emailOffset = builder.CreateString(Email ?? "");
            var phoneOffset = builder.CreateString(Phone ?? "");
            var roleOffset = builder.CreateString(Role ?? "User");

            BabyQueen.CAL.FBS.User.StartUser(builder);
            BabyQueen.CAL.FBS.User.AddId(builder, idOffset);
            BabyQueen.CAL.FBS.User.AddName(builder, nameOffset);
            BabyQueen.CAL.FBS.User.AddUsername(builder, usernameOffset);
            BabyQueen.CAL.FBS.User.AddEmail(builder, emailOffset);
            BabyQueen.CAL.FBS.User.AddPhone(builder, phoneOffset);
            BabyQueen.CAL.FBS.User.AddRole(builder, roleOffset);
            
            var offset = BabyQueen.CAL.FBS.User.EndUser(builder);
            builder.Finish(offset.Value);
            
            return builder.SizedByteArray();
        }
    }
}
