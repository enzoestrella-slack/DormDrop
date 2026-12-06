using Microsoft.EntityFrameworkCore;

namespace DormDrop.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }                 // PK
        public int Quantity { get; set; }

        [Precision(18, 2)]
        public decimal UnitPrice { get; set; }                // price at time of order

        public int OrderId { get; set; }                      // FK → Order
        public Order? Order { get; set; }

        public int ProductId { get; set; }                    // FK → Product
        public Product? Product { get; set; }
    }
}