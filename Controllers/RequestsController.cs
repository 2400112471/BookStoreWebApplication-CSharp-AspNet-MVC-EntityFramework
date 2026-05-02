using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace BookStore.Web.Controllers
{
    public class RequestsController : Controller
    {
        private readonly HttpClient _http;

        public RequestsController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("api");
        }

        // Admin: View all requests
        public async Task<IActionResult> Index()
        {
            var requests = await _http.GetFromJsonAsync<List<UserRequest>>("userrequests");
            return View(requests ?? new List<UserRequest>());
        }

        // User: Create request
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(UserRequest request)
        {
            var response = await _http.PostAsJsonAsync("userrequests", request);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "Failed to submit request.");
            return View(request);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id, string? note)
        {
            await _http.PostAsync($"userrequests/{id}/approve?note={note}", null);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Deny(int id, string? note)
        {
            await _http.PostAsync($"userrequests/{id}/deny?note={note}", null);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _http.DeleteAsync($"userrequests/{id}");
            return RedirectToAction("Index");
        }
    }
}
