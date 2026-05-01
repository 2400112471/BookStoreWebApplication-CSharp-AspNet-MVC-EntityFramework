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

        // FK to User
        public string? UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; } = null!;
    }
}
