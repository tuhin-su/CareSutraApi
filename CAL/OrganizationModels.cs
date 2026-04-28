using System;
using BabyQueen.Infrastructure;
using Google.FlatBuffers;
using BabyQueen.CAL.FBS;

namespace BabyQueen.CAL
{
    public class Organization : BabyQueenSerializableBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public override byte[] Serialize()
        {
            var builder = new FlatBufferBuilder(1024);
            var idOffset = builder.CreateString(Id.ToString());
            var nameOffset = builder.CreateString(Name ?? "");
            var typeOffset = builder.CreateString(Type ?? "");
            var addressOffset = builder.CreateString(Address ?? "");
            var cityOffset = builder.CreateString(City ?? "");
            var stateOffset = builder.CreateString(State ?? "");
            var emailOffset = builder.CreateString(Email ?? "");

            BabyQueen.CAL.FBS.Organization.StartOrganization(builder);
            BabyQueen.CAL.FBS.Organization.AddId(builder, idOffset);
            BabyQueen.CAL.FBS.Organization.AddName(builder, nameOffset);
            BabyQueen.CAL.FBS.Organization.AddTypeInfo(builder, typeOffset);
            BabyQueen.CAL.FBS.Organization.AddAddress(builder, addressOffset);
            BabyQueen.CAL.FBS.Organization.AddCity(builder, cityOffset);
            BabyQueen.CAL.FBS.Organization.AddState(builder, stateOffset);
            BabyQueen.CAL.FBS.Organization.AddEmail(builder, emailOffset);
            BabyQueen.CAL.FBS.Organization.AddIsActive(builder, IsActive);
            
            var offset = BabyQueen.CAL.FBS.Organization.EndOrganization(builder);
            builder.Finish(offset.Value);
            return builder.SizedByteArray();
        }
    }

    public class Employee : BabyQueenSerializableBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OrganizationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public override byte[] Serialize()
        {
            var builder = new FlatBufferBuilder(1024);
            var idOffset = builder.CreateString(Id.ToString());
            var orgIdOffset = builder.CreateString(OrganizationId.ToString());
            var nameOffset = builder.CreateString(Name ?? "");
            var roleOffset = builder.CreateString(Role ?? "");

            BabyQueen.CAL.FBS.Employee.StartEmployee(builder);
            BabyQueen.CAL.FBS.Employee.AddId(builder, idOffset);
            BabyQueen.CAL.FBS.Employee.AddOrganizationId(builder, orgIdOffset);
            BabyQueen.CAL.FBS.Employee.AddName(builder, nameOffset);
            BabyQueen.CAL.FBS.Employee.AddRole(builder, roleOffset);
            
            var offset = BabyQueen.CAL.FBS.Employee.EndEmployee(builder);
            builder.Finish(offset.Value);
            return builder.SizedByteArray();
        }
    }
}
