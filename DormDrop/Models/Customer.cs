namespace DormDrop.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }                  // PK
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public ICollection<Order> Orders { get; set; } = new List<Order>(); // 1 customer → many orders
    }
}