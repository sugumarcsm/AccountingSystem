namespace Accounting.Core.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public decimal GST { get; set; }
    }
}
