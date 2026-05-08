using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // ensure only logged-in users can access
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. Get current user's cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var items = await _context.CartItems
                .Include(c => c.Book)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();

            return Ok(items);
        }

        // 2. Add book to cart
        [HttpPost("add/{bookId}")]
        public async Task<IActionResult> AddToCart(int bookId, [FromQuery] int quantity = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound("Book not found");

            var existing = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == user.Id && c.BookId == bookId);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                var newItem = new CartItem
                {
                    UserId = user.Id,
                    BookId = bookId,
                    Quantity = quantity
                };
                _context.CartItems.Add(newItem);
            }

            await _context.SaveChangesAsync();
            return Ok("Book added to cart");
        }

        // 3. Remove book from cart
        [HttpDelete("remove/{bookId}")]
        public async Task<IActionResult> RemoveFromCart(int bookId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var item = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == user.Id && c.BookId == bookId);

            if (item == null) return NotFound("Item not found in cart");

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok("Book removed from cart");
        }

        // 4. Clear cart
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var items = _context.CartItems.Where(c => c.UserId == user.Id);
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return Ok("Cart cleared");
        }
    }
}
