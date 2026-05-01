using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Security.Claims;

namespace BookStore.Web.Controllers
{
    public class UserRequestsController : Controller
    {
        private readonly HttpClient _http;
        private readonly ApplicationDbContext _context;
        public UserRequestsController(IHttpClientFactory factory, ApplicationDbContext context)
    {
        _http = factory.CreateClient("api");
        _context = context; // ✅ now properly injected
    }


        // GET: UserRequests
        public async Task<IActionResult> Index()
        {
            var email = User.Identity?.Name;
            if (email == null)
            {
                return Unauthorized();
            }

            var requests = await _context.UserRequests
                .Include(r => r.User)                 // include user so we can filter by email
                .Where(r => r.User != null && r.User.Email == email)
                .ToListAsync();

            return View(requests);
        }


        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(UserRequest req)
        {
            if (ModelState.IsValid)
            {
                // Get the logged-in user's Identity Id (matches AspNetUsers.Id)
                var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);

                if (userId == null)
                {
                    return Unauthorized(); // not logged in
                }

                // Assign the correct FK
                req.UserId = userId;
                req.CreatedAt = DateTime.UtcNow;
                req.Status = "Pending";

                var res = await _http.PostAsJsonAsync("UserRequests", req);

                if (res.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }

            return View(req);
        }

        public IActionResult Approve()
        {
            return View();
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var req = await _http.GetFromJsonAsync<UserRequest>($"UserRequests/{id}");
            if (req == null) return NotFound();
            return View(req);
        }

        // POST: Edit
        [HttpPost]
        public async Task<IActionResult> Edit(UserRequest req)
        {
            if (ModelState.IsValid)
            {
                await _http.PutAsJsonAsync($"UserRequests/{req.Id}", req);
                return RedirectToAction(nameof(Index));
            }
            return View(req);
        }

        // POST: Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _http.DeleteAsync($"UserRequests/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
