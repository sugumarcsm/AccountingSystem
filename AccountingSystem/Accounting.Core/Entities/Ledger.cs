using System;

namespace Accounting.Core.Entities
{
    public class Ledger
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime EntryDate { get; set; }
        public string? Description { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }

        public Customer? Customer { get; set; }
    }
}
