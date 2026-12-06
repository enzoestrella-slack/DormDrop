using Microsoft.EntityFrameworkCore;

namespace DormDrop.Models
{
    public class Order
    {
        public int OrderId { get; set; }                     // PK
        public DateTime OrderDate { get; set; } = DateTime.Now;

        public string OrderStatus { get; set; } = "Confirmed"; // Confirmed, Preparing, Out for Delivery, Delivered
        public string DeliveryAddress { get; set; } = string.Empty;
        public string DeliverySchedule { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal DeliveryFee { get; set; }

        [Precision(18, 2)]
        public decimal TotalAmount { get; set; }              // items + delivery fee

        public int CustomerId { get; set; }                   // FK → Customer
        public Customer? Customer { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>(); // 1 order → many items
    }
}