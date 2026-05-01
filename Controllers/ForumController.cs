using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Controllers
{
    [Authorize]
    public class ForumController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ForumController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private Task<ApplicationUser> GetCurrentUser() => _userManager.GetUserAsync(User);

        // Show all posts
        public async Task<IActionResult> Index()
        {
            var posts = await _context.ForumPosts
                .Include(p => p.User)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(posts);
        }

        // Show post details with comments
        public async Task<IActionResult> Details(int id)
        {
            var post = await _context.ForumPosts
                .Include(p => p.User)
                .Include(p => p.Comments)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();
            return View(post);
        }

        // Create Post (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Create Post (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ForumPost model)
        {
          //  if (ModelState.IsValid)
            //{
                var user = await GetCurrentUser();
                model.UserId = user.Id;
                model.CreatedAt = DateTime.UtcNow;
                _context.ForumPosts.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
           // }
            return View(model);
        }

        // Add Comment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int postId, string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return RedirectToAction("Details", new { id = postId });

            var user = await GetCurrentUser();
            var comment = new ForumComment
            {
                Content = content,
                ForumPostId = postId,   // FIXED (was PostId before)
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow
            };



            _context.ForumComments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = postId });
        }
    }
}
