using System;

namespace BabyQueen.CAL
{
    public class Sale
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? FacilityId { get; set; }
        public Guid? PatientId { get; set; }
        public Guid? PrescriptionId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Organization? Facility { get; set; }
        public Patient? Patient { get; set; }
        public Prescription? Prescription { get; set; }
        public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    }
}
