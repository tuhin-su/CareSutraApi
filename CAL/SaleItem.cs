using System;

namespace BabyQueen.CAL
{
    public class SaleItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid SaleId { get; set; }
        public Guid? MedicineId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }

        // Navigation Properties
        public Sale? Sale { get; set; }
        public Medicine? Medicine { get; set; }
    }
}
