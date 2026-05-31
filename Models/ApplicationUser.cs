using Microsoft.AspNetCore.Identity;

namespace BookStore.Web.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? DisplayName { get; set; }

        public DateTime? SuspendedUntil { get; set; } // 🚨 New: suspension date

        // Navigation properties
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public ICollection<ForumPost> ForumPosts { get; set; } = new List<ForumPost>();
        public ICollection<ForumComment> ForumComments { get; set; } = new List<ForumComment>();
    }
}
