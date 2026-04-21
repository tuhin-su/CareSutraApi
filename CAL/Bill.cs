using System;

namespace BabyQueen.CAL
{
    public class Bill
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? FacilityId { get; set; }
        public Guid? PatientId { get; set; }
        public Guid? AppointmentId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Organization? Facility { get; set; }
        public Patient? Patient { get; set; }
        public Appointment? Appointment { get; set; }
        public ICollection<BillItem> Items { get; set; } = new List<BillItem>();
    }
}
