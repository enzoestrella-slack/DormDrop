using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DormDrop.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(100)]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 100000, ErrorMessage = "Price must be greater than 0.")]
        [Precision(18, 2)]
        public decimal Price { get; set; }

        [Range(0, 10000, ErrorMessage = "Stock can't be negative.")]
        public int Stock { get; set; }

        [Display(Name = "Image Path")]
        public string? ImagePath { get; set; }

        [Required(ErrorMessage = "Please choose a category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}