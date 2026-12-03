using System.Security;

namespace weblan3.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public String? image { get; set; }
        public double? Price { get; set; }

        public double? Discount { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<OrderProduct>? OrderProducts { get; set; }
    }
}
