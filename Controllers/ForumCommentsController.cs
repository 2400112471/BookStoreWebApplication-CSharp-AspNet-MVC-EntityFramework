using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Controllers
{
    public class ForumCommentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ForumCommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ForumComments
        public async Task<IActionResult> Index()
        {
            var comments = _context.ForumComments
                .Include(c => c.ForumPost);
            return View(await comments.ToListAsync());
        }

        // GET: ForumComments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var forumComment = await _context.ForumComments
                .Include(c => c.ForumPost)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (forumComment == null) return NotFound();

            return View(forumComment);
        }

        // GET: ForumComments/Create
        public IActionResult Create()
        {
            ViewData["ForumPostId"] = new SelectList(_context.ForumPosts, "Id", "Title");
            return View();
        }

        // POST: ForumComments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Content,CreatedAt,ForumPostId")] ForumComment forumComment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(forumComment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ForumPostId"] = new SelectList(_context.ForumPosts, "Id", "Title", forumComment.ForumPostId);
            return View(forumComment);
        }

        // GET: ForumComments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var forumComment = await _context.ForumComments.FindAsync(id);
            if (forumComment == null) return NotFound();

            ViewData["ForumPostId"] = new SelectList(_context.ForumPosts, "Id", "Title", forumComment.ForumPostId);
            return View(forumComment);
        }

        // POST: ForumComments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Content,CreatedAt,ForumPostId")] ForumComment forumComment)
        {
            if (id != forumComment.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(forumComment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ForumComments.Any(e => e.Id == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ForumPostId"] = new SelectList(_context.ForumPosts, "Id", "Title", forumComment.ForumPostId);
            return View(forumComment);
        }

        // GET: ForumComments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var forumComment = await _context.ForumComments
                .Include(c => c.ForumPost)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (forumComment == null) return NotFound();

            return View(forumComment);
        }

        // POST: ForumComments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var forumComment = await _context.ForumComments.FindAsync(id);
            if (forumComment != null)
            {
                _context.ForumComments.Remove(forumComment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
