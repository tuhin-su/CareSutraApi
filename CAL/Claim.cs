using System;

namespace BabyQueen.CAL
{
    public class Claim
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? PatientId { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? BillId { get; set; }
        public decimal ClaimAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Patient? Patient { get; set; }
        public Organization? Company { get; set; }
        public Bill? Bill { get; set; }
    }
}
