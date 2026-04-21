using System;

namespace BabyQueen.CAL
{
    public class Inventory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? FacilityId { get; set; }
        public Guid? MedicineId { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public DateOnly? ExpiryDate { get; set; }

        // Navigation Properties
        public Organization? Facility { get; set; }
        public Medicine? Medicine { get; set; }
    }
}
