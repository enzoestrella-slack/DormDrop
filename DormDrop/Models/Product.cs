using Microsoft.EntityFrameworkCore;

namespace DormDrop.Models
{
    public class Product
    {
        public int ProductId { get; set; }                   // PK
        public string Name { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal Price { get; set; }

        public int Stock { get; set; }
        public string? ImagePath { get; set; }                // e.g. /images/rice.png (optional)

        public int CategoryId { get; set; }                   // FK → Category
        public Category? Category { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}