using System;

namespace BabyQueen.CAL
{
    public class BillItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BillId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }

        // Navigation Properties
        public Bill? Bill { get; set; }
    }
}
