using System;

namespace BabyQueen.CAL
{
    public class Appointment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? FacilityId { get; set; }
        public Guid? DoctorId { get; set; }
        public Guid? PatientId { get; set; }
        public DateOnly? AppointmentDate { get; set; }
        public TimeOnly? AppointmentTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Organization? Facility { get; set; }
        public Doctor? Doctor { get; set; }
        public Patient? Patient { get; set; }
    }
}
