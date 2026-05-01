using BookStore.Web.Data;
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

        
        [HttpGet("mine")]
        public async Task<IActionResult> GetMyRequests()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (email == null) return Unauthorized();

            var myRequests = await _context.UserRequests
                .Include(r => r.User) // join with ApplicationUser
                .Where(r => r.User != null && r.User.Email == email)
                .ToListAsync();

            return Ok(myRequests);
        }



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

}
