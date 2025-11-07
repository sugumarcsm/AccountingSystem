using System;
using System.Collections.Generic;

namespace Accounting.Core.Entities
{
    public class Invoice
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }

        public Customer? Customer { get; set; }
        public List<InvoiceItem> Items { get; set; } = new();
    }
}
