using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace BookStore.Web.Controllers
{
    [Authorize(Policy = "AdminEmailOnly")]
    public class AdminRequestsController : Controller
    {
        private readonly HttpClient _http;
        private readonly ApplicationDbContext _context;
        public AdminRequestsController(IHttpClientFactory factory, ApplicationDbContext context)
        {
            _http = factory.CreateClient("api");
            _context = context; // ✅ now properly injected
        }

        // GET: AdminRequests
        public async Task<IActionResult> Index()
        {
            var requests = await _http.GetFromJsonAsync<IEnumerable<UserRequest>>("UserRequests");
            return View(requests ?? new List<UserRequest>());
        }
        /*
        [HttpPost]
        public async Task<IActionResult> Approve(int id, string? note)
        {
            await _http.PostAsync($"UserRequests/{id}/approve?note={note}", null);
            return RedirectToAction(nameof(Index));
        }*/

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.UserRequests.FindAsync(id);
            if (request == null) return NotFound();

            if (request.Status != "Pending")
                return BadRequest("Request already processed");

            // Instead of changing status here,
            // just redirect to BookController so Admin can finish creating the book
            return RedirectToAction("CreateFromRequest", "AdminBooks", new { requestId = id });
        }


        [HttpPost]
        public async Task<IActionResult> Deny(int id, string? note)
        {
            await _http.PostAsync($"UserRequests/{id}/deny?note={note}", null);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _http.DeleteAsync($"UserRequests/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
