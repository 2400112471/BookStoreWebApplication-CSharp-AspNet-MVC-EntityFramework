using BookStore.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Bookstore tables
        public DbSet<Book> Books { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ForumPost> ForumPosts { get; set; }
        public DbSet<ForumComment> ForumComments { get; set; }
        public DbSet<Category> Categories { get; set; }
        /* data after migration
        INSERT INTO Categories(Name) VALUES('Non-Fiction');
        INSERT INTO Categories(Name) VALUES('Science');
        INSERT INTO Categories(Name) VALUES('Programming');
        */

        public DbSet<UserRequest> UserRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // keep Identity tables

            // --- Decimal precision for money ---
            modelBuilder.Entity<Book>()
                .Property(b => b.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasColumnType("decimal(18,2)");

            // --- Relationships ---

            // CartItem ↔ User
            modelBuilder.Entity<CartItem>()
                .HasOne(c => c.User)
                .WithMany(u => u.CartItems)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order ↔ User
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ForumPost ↔ User
            modelBuilder.Entity<ForumPost>()
                .HasOne(p => p.User)
                .WithMany(u => u.ForumPosts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ForumComment ↔ User
            modelBuilder.Entity<ForumComment>()
                .HasOne(c => c.User)
                .WithMany(u => u.ForumComments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ForumComment ↔ ForumPost
            modelBuilder.Entity<ForumComment>()
                .HasOne(fc => fc.ForumPost)
                .WithMany(fp => fp.Comments)
                .HasForeignKey(fc => fc.ForumPostId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserRequest>()
        .HasOne(r => r.User)
        .WithMany()   // or .WithMany(u => u.UserRequests) if you add a collection
        .HasForeignKey(r => r.UserId)
        .OnDelete(DeleteBehavior.Restrict);
            // --- Seeding Roles only (no admin user) ---
            string ADMIN_ROLE_ID = "2d1f6d5b-3a78-44b4-9c41-4afc1d6c1111";
            string USER_ROLE_ID = "6c7b0a4e-1a7b-49e2-bb9e-2d44f4c22222";

            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = ADMIN_ROLE_ID, Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = USER_ROLE_ID, Name = "User", NormalizedName = "USER" }
            );
        }
    }
}
