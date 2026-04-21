using System;

namespace BabyQueen.CAL
{
    public class PrescriptionItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PrescriptionId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;

        // Navigation Properties
        public Prescription? Prescription { get; set; }
    }
}
