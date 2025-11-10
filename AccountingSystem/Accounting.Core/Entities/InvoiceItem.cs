namespace Accounting.Core.Entities
{
    public class InvoiceItem
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal GSTAmount { get; set; }

        public Invoice? Invoice { get; set; }
        public Item? Item { get; set; }
    }
}
