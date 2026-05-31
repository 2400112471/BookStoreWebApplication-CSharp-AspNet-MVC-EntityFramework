using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Controllers
{
    [Authorize]
    public class AdminBooksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminBooksController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<bool> IsAdmin()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.Email?.ToLower() == "admin@gmail.com";
        }

        // GET: AdminBooks
        public async Task<IActionResult> Index()
        {
            if (!await IsAdmin()) return Forbid();

            var books = await _context.Books.Include(b => b.Category).ToListAsync();
            return View(books);
        }

        // GET: AdminBooks/Create
        public async Task<IActionResult> Create()
        {
            if (!await IsAdmin()) return Forbid();

            LoadDropdowns();
            return View();
        }

        // POST: AdminBooks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (!await IsAdmin()) return Forbid();

            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(book.CategoryId);
            return View(book);
        }

        // GET: AdminBooks/CreateFromRequest
        // GET: AdminBooks/CreateFromRequest
        public async Task<IActionResult> CreateFromRequest(int requestId)
        {
            if (!await IsAdmin()) return Forbid();

            var request = await _context.UserRequests.FindAsync(requestId);
            if (request == null) return NotFound();

            // Pre-fill Book fields from UserRequest
            var book = new Book
            {
                Title = request.Title,
                Description = request.Description,
                CategoryId = request.CategoryId,
                Author = request.Author,
                Price = request.Price ?? 0,
                ImageUrl = request.ImageUrl
            };

            ViewBag.RequestId = requestId;
            LoadDropdowns(book.CategoryId);

            return View(book); // 👉 points to CreateFromRequest.cshtml
        }

        // POST: AdminBooks/CreateFromRequest
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFromRequest(Book book, int requestId, string? AdminNote)
        {
            if (!await IsAdmin()) return Forbid();

            if (ModelState.IsValid)
            {
                _context.Books.Add(book);

                var req = await _context.UserRequests.FindAsync(requestId);
                if (req != null)
                {
                    req.Status = "Approved";
                    req.AdminNote = string.IsNullOrWhiteSpace(AdminNote)
                        ? "Published as book"
                        : AdminNote;

                    _context.UserRequests.Update(req); // ✅ ensure EF tracks the change
                }

                await _context.SaveChangesAsync();

                // ✅ redirect back to requests list
                return RedirectToAction("Index", "AdminRequests");
            }

            ViewBag.RequestId = requestId;
            LoadDropdowns(book.CategoryId);
            return View(book);
        }




        // GET: AdminBooks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!await IsAdmin()) return Forbid();
            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            LoadDropdowns(book.CategoryId);
            return View(book);
        }

        // POST: AdminBooks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (!await IsAdmin()) return Forbid();
            if (id != book.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Books.Any(e => e.Id == book.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(book.CategoryId);
            return View(book);
        }

        // GET: AdminBooks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!await IsAdmin()) return Forbid();
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (book == null) return NotFound();

            return View(book);
        }

        // POST: AdminBooks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await IsAdmin()) return Forbid();

            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // Helper to load dropdowns
        private void LoadDropdowns(int? selectedCategoryId = null)
        {
            var categories = _context.Categories.ToList();
            ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", selectedCategoryId);

            // Keep consistent options
            ViewData["Statuses"] = new List<string> { "Draft", "Published" };
        }

    }
}
