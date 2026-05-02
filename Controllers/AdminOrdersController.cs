using BookStore.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Controllers
{
    [Authorize] // must be logged in
    public class AdminOrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminOrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: AdminOrders
        public async Task<IActionResult> Index()
        {
            // Only admin@gmail.com allowed
            if (User.Identity?.Name != "admin@gmail.com")
                return Forbid();

            var orders = await _context.Orders
                .Include(o => o.User)
                .ToListAsync();

            return View(orders);
        }

        // GET: AdminOrders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (User.Identity?.Name != "admin@gmail.com")
                return Forbid();

            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
