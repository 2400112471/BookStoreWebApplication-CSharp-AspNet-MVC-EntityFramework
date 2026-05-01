<<<<<<< HEAD
﻿using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BookStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRequestsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/UserRequests
        [HttpGet]
        public IActionResult GetAll() => Ok(_context.UserRequests.ToList());

        // GET: api/UserRequests/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var req = _context.UserRequests.Find(id);
            if (req == null) return NotFound();
            return Ok(req);
        }

        // POST: api/UserRequests
        [HttpPost]
        public IActionResult Create([FromBody] UserRequest request)
        {
            request.Status = "Pending";
            request.CreatedAt = DateTime.UtcNow;

            _context.UserRequests.Add(request);
            _context.SaveChanges();

            return Ok(request);
        }

        // PUT: api/UserRequests/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UserRequest updated)
        {
            var req = _context.UserRequests.Find(id);
            if (req == null) return NotFound();

            req.Title = updated.Title;
            req.Description = updated.Description;
            req.CategoryId = updated.CategoryId;
            req.AdminNote = updated.AdminNote;

            _context.SaveChanges();
            return Ok(req);
        }

        [HttpPost("{id}/approve")]
        public IActionResult Approve(int id, [FromQuery] string? note)
        {
            var req = _context.UserRequests.Find(id);
            if (req == null) return NotFound();

            req.Status = "Approved";
            req.AdminNote = note;
            _context.SaveChanges();

            return Ok(req);
        }

        [HttpPost("{id}/deny")]
        public IActionResult Deny(int id, [FromQuery] string? note)
        {
            var req = _context.UserRequests.Find(id);
            if (req == null) return NotFound();

            req.Status = "Denied";
            req.AdminNote = note;
            _context.SaveChanges();

            return Ok(req);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var req = _context.UserRequests.Find(id);
            if (req == null) return NotFound();

            _context.UserRequests.Remove(req);
            _context.SaveChanges();
            return NoContent();
        }
    }

=======
﻿using BookStore.Web.Models;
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
>>>>>>> e7e164c43fce3c21bf26250438870335018e273d
}
