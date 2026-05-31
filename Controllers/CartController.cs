using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStore.Web.Data;
using BookStore.Web.Models;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var cartItems = await _context.CartItems
            .Include(c => c.Book)
            .Where(c => c.UserId == user.Id)
            .ToListAsync();

        return View(cartItems);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int bookId, int quantity = 1)
    {
        var user = await _userManager.GetUserAsync(User);
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.BookId == bookId && c.UserId == user.Id);

        if (cartItem == null)
        {
            cartItem = new CartItem
            {
                BookId = bookId,
                UserId = user.Id,
                Quantity = quantity
            };
            _context.CartItems.Add(cartItem);
        }
        else
        {
            cartItem.Quantity += quantity;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, int quantity)
    {
        var user = await _userManager.GetUserAsync(User);
        var cartItem = await _context.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == user.Id);

        if (cartItem == null) return NotFound();

        if (quantity <= 0)
        {
            _context.CartItems.Remove(cartItem);
        }
        else
        {
            cartItem.Quantity = quantity;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Remove(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        var cartItem = await _context.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == user.Id);

        if (cartItem != null)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }

    
}
