using System;

namespace BabyQueen.CAL
{
    public class Plan
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal CoverageAmount { get; set; }
        public string Description { get; set; } = string.Empty;

        // Navigation Properties
        public Organization? Company { get; set; }
    }
}
