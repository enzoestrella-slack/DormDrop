using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DormDrop.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        [Display(Name = "Status")]
        public string OrderStatus { get; set; } = "Confirmed";

        [Required(ErrorMessage = "Delivery address is required.")]
        [StringLength(200)]
        [Display(Name = "Drop-off Location")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Delivery schedule is required.")]
        [StringLength(100)]
        [Display(Name = "Delivery Schedule")]
        public string DeliverySchedule { get; set; } = string.Empty;

        [Required(ErrorMessage = "Payment method is required.")]
        [StringLength(30)]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = string.Empty;

        [Range(0, 10000, ErrorMessage = "Delivery fee can't be negative.")]
        [Precision(18, 2)]
        [Display(Name = "Delivery Fee")]
        public decimal DeliveryFee { get; set; } = 20;

        [Precision(18, 2)]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Please choose a customer.")]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
