using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DormDrop.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        public int Quantity { get; set; } = 1;

        [Precision(18, 2)]
        [Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        [Required(ErrorMessage = "Please choose an order.")]
        [Display(Name = "Order")]
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        [Required(ErrorMessage = "Please choose a product.")]
        [Display(Name = "Product")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
