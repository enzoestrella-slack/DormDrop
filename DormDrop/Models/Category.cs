namespace DormDrop.Models
{
    public class Category
    {
        public int CategoryId { get; set; }                  // PK
        public string Name { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>(); // 1 category → many products
    }
}