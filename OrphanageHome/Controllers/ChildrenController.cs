using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrphanageHome.Data;
using OrphanageHome.Models;

namespace OrphanageHome.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ChildrenController : ControllerBase
    {
        private readonly OrphanageHomeContext _context;

        public ChildrenController(OrphanageHomeContext _context)
        {
            this._context = _context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllChildren()
        {
            var children = await _context.Children.Where(u => u.Status == "Active").AsNoTracking().ToListAsync();
            return Ok(children);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("child")]
        public async Task<IActionResult> createChild(ChildrenRequest request)
        {

            if (User.Identity?.IsAuthenticated != true)
            {
                return Unauthorized(new { message = "You must be logged in to do this" });
            }

            if (!User.IsInRole("Admin"))
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { message = "Access denied. Only Admins can create a child record" });
            }

            var child = new Child
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = request.DateOfBirth,
                Status = "Active",
                AdmissionDate = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            _context.Children.Add(child);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created ,child);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("delete/{id}")]
        public async Task<IActionResult> deteleChild(int id)
        {
            var child = await _context.Children.FirstOrDefaultAsync(c => c.ChildId == id);

            if (child == null)
            {
                return NotFound("The child record was not found");
            }

            if (child.Status == "Archived")
            {
                return Conflict("This child record is already deleted");
            }

            child.Status = "Archived";
            await _context.SaveChangesAsync();

            return Ok(new {message =  "Child record deleted successfully", child.FirstName });
        }
    }

    public class ChildrenRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}
