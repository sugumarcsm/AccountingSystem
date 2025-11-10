namespace Accounting.Core.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty; // "Incoming" or "Outgoing"
        public string Mode { get; set; } = string.Empty; // "Cash", "Bank", "UPI"
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string? ReferenceNo { get; set; }

        // optional links
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int? VendorId { get; set; }
        public Vendor? Vendor { get; set; }

        public int? InvoiceId { get; set; }
        public Invoice? Invoice { get; set; }

        // ledger entry
        public int? LedgerId { get; set; }
        public Ledger? Ledger { get; set; }
    }
}
