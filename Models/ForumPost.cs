using System.ComponentModel.DataAnnotations;

namespace BookStore.Web.Models
{
    public class ForumPost
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        // image
        [Url]
        public string ImageUrl { get; set; } = string.Empty;

        // FK to User
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        // Comments
        public List<ForumComment> Comments { get; set; } = new();

        // --- Book Request extras ---
        public bool IsBookRequest { get; set; }   // If true → post is a book request
        public string? RequestedBookTitle { get; set; } // Optional book title requested
    }
}
