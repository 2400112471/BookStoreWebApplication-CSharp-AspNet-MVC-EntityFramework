using BookStore.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace BookStore.Web.Controllers
{
    [Authorize(Policy = "AdminEmailOnly")]
    public class AdminRequestsController : Controller
    {
        private readonly HttpClient _http;

        public AdminRequestsController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("api");
        }

        // GET: AdminRequests
        public async Task<IActionResult> Index()
        {
            var requests = await _http.GetFromJsonAsync<IEnumerable<UserRequest>>("UserRequests");
            return View(requests ?? new List<UserRequest>());
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id, string? note)
        {
            await _http.PostAsync($"UserRequests/{id}/approve?note={note}", null);
            return RedirectToAction(nameof(Index));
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
