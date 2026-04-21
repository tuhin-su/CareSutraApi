using System;

namespace BabyQueen.CAL
{
    public class UserOrganization
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public Guid OrganizationId { get; set; }
        public Guid? RoleId { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public User? User { get; set; }
        public Organization? Organization { get; set; }
        public Role? Role { get; set; }
    }
}
