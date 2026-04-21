using System;

namespace BabyQueen.CAL
{
    public class Prescription
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? AppointmentId { get; set; }
        public Guid? FacilityId { get; set; }
        public Guid? DoctorId { get; set; }
        public Guid? PatientId { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Appointment? Appointment { get; set; }
        public Organization? Facility { get; set; }
        public Doctor? Doctor { get; set; }
        public Patient? Patient { get; set; }
        public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
    }
}
