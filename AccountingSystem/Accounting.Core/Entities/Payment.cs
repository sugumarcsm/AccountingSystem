using System;

namespace Accounting.Core.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidDate { get; set; }
        public string? Mode { get; set; }  // Cash, UPI, Bank, etc.

        public Invoice? Invoice { get; set; }
    }
}
