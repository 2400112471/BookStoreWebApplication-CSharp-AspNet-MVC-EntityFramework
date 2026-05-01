namespace BookStore.Web.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        // FK to ApplicationUser
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        
        // Navigation
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Computed total
        public decimal Total => OrderItems.Sum(i => i.Price * i.Quantity);
    }
}
