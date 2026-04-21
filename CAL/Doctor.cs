using System;

namespace BabyQueen.CAL
{
    public class Doctor
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string Qualification { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }

        // Navigation Properties
        public User? User { get; set; }
    }
}
