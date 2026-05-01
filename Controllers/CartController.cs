using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;   // ✅ fixed
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) // ✅ fixed
        {
            _context = context;
            _userManager = userManager;
        }

        private Task<ApplicationUser> GetCurrentUser() => _userManager.GetUserAsync(User);

        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUser();
            var items = await _context.CartItems.Include(c => c.Book)
                .Where(c => c.UserId == user.Id)
                .ToListAsync();
            return View(items);
        }

        public async Task<IActionResult> Add(int bookId)
        {
            var user = await GetCurrentUser();
            var item = await _context.CartItems.FirstOrDefaultAsync(c => c.BookId == bookId && c.UserId == user.Id);

            if (item == null)
            {
                item = new CartItem { BookId = bookId, Quantity = 1, UserId = user.Id };
                _context.CartItems.Add(item);
            }
            else
            {
                item.Quantity++;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Checkout()
        {
            var user = await GetCurrentUser();
            var items = await _context.CartItems.Include(c => c.Book).Where(c => c.UserId == user.Id).ToListAsync();

            if (!items.Any()) return RedirectToAction("Index");

            var order = new Order { UserId = user.Id };
            foreach (var i in items)
            {
                order.OrderItems.Add(new OrderItem { BookId = i.BookId, Quantity = i.Quantity, Price = i.Book.Price }); // ✅ added Price
            }

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return RedirectToAction("History");
        }

        public async Task<IActionResult> History()
        {
            var user = await GetCurrentUser();
            var orders = await _context.Orders.Include(o => o.OrderItems).ThenInclude(i => i.Book)
                .Where(o => o.UserId == user.Id).ToListAsync();
            return View(orders);
        }
    }
}
