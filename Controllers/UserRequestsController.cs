using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace BookStore.Web.Controllers
{
    public class UserRequestsController : Controller
    {
        private readonly HttpClient _http;

        public UserRequestsController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("api");
        }

        // GET: UserRequests
        public async Task<IActionResult> Index()
        {
            var requests = await _http.GetFromJsonAsync<IEnumerable<UserRequest>>("UserRequests");
            return View(requests ?? new List<UserRequest>());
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
                var res = await _http.PostAsJsonAsync("UserRequests", req);
                if (res.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }
            return View(req);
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
