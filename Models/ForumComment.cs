using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Web.Models
{
    public class ForumComment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // User
        [ForeignKey("User")]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        // Forum Post (relation fix here)
        [ForeignKey("ForumPost")]
        public int ForumPostId { get; set; }   // ✅ FIXED (was missing)
        public ForumPost ForumPost { get; set; } = null!;
    }
}
