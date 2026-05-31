namespace BookStore.Web.Models
{
    public class UserRequest
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public string Status { get; set; } = "Pending";
        public string? AdminNote { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Extra fields (like Book)
        public string? Author { get; set; }
        public decimal? Price { get; set; }
        public string? ImageUrl { get; set; }

        // FK to User
        public string? UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; } = null!;
    }
}
