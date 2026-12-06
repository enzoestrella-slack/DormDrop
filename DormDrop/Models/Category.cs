using System.ComponentModel.DataAnnotations;

namespace DormDrop.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(50, ErrorMessage = "Name can't be longer than 50 characters.")]
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}