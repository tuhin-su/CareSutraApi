using System;

namespace BabyQueen.CAL
{
    public class UserPermission
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public Guid PermissionId { get; set; }
        public bool IsAllowed { get; set; }

        // Navigation Properties
        public User? User { get; set; }
        public Permission? Permission { get; set; }
    }
}
