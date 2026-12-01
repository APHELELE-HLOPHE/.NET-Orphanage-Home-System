using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrphanageHome.Data;
using OrphanageHome.Models;
using OrphanageHome.Services;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace OrphanageHome.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class VisitController : ControllerBase
    {
        private readonly OrphanageHomeContext _context;
        private readonly IEmailService _email;

        public VisitController(OrphanageHomeContext _context, IEmailService email)
        {
            this._context = _context;
            _email = email;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        [HttpPost("book")]
        public async Task<IActionResult> BookVisit(VisitRequest request)
        {
            int? currentUserId = CurrentUserId;

            if (currentUserId is null)
                return Unauthorized(new { message = "You must be logged in to book a visit." });

            if (request.VisitDate <= DateTime.UtcNow)
                return BadRequest(new { message = "The visit date must be in the future." });


            int? currentUser = CurrentUserId;

            var visit = new Visit
            {
                VisitDate = request.VisitDate,
                Status = "Pending",
                Purpose = request.Purpose,
                Notes = request.Notes,
                VisitorUserId = currentUserId.Value
            };

            _context.Visits.Add(visit);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "The visit was booked successfully",
                visit.VisitDate,
                visit.Status
            });
        }

        [HttpGet("mine")]
        public async Task<IActionResult> GetMyVisits()
        {
            int? currentUserId = CurrentUserId;

            if (currentUserId is null)
                return Unauthorized(new { message = "You must be logged in to view your visits." });

            var visits = await _context.Visits
                .Where(v => v.VisitorUserId == currentUserId.Value)
                .OrderByDescending(v => v.VisitDate)
                .Select(v => new
                {
                    v.VisitId,
                    v.VisitDate,
                    v.Status,
                    v.Purpose,
                    v.Notes
                })
                .AsNoTracking()
                .ToListAsync();

            return Ok(visits);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> getAllVisitBookings()
        {
            var visits = await _context.Visits
                .AsNoTracking()
                .Join(_context.Users,
                      v => v.VisitorUserId,
                      u => u.UserId,
                      (v, u) => new
                      {
                          v.VisitId,
                          v.VisitorUserId,
                          v.VisitDate,
                          v.Status,
                          v.Purpose,
                          v.Notes,
                          VisitorName = u.FirstName + " " + u.LastName,
                          VisitorEmail = u.Email
                      })
                .OrderByDescending(x => x.VisitDate)
                .ToListAsync();

            return Ok(visits);
        }

        private static readonly string[] AllowedDecisions = { "Approved", "Rejected" };

        [Authorize(Roles = "Admin")]
        [HttpPut("approve/{id}")]
        public async Task<IActionResult> approveVisit([FromBody] ApproveRequest request, int id)
        {
            if (!AllowedDecisions.Contains(request.Status))
                return BadRequest(new { message = "Status must be Approved or Rejected." });

            var visit = await _context.Visits.FirstOrDefaultAsync(v => v.VisitId == id);
            if (visit == null)
                return NotFound(new { message = "The visit was not found" });

            if (visit.Status != "Pending")
                return Conflict(new { message = $"This visit has already been {visit.Status.ToLower()}." });

            visit.Status = request.Status;
            await _context.SaveChangesAsync();

            var visitor = await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == visit.VisitorUserId);

            var emailSent = false;
            if (visitor != null)
            {
                emailSent = await _email.SendVisitDecisionAsync(
                    visitor.Email,
                    $"{visitor.FirstName} {visitor.LastName}",
                    visit.VisitDate,
                    visit.Status,
                    visit.Purpose);
            }

            return Ok(new
            {
                message = emailSent
                    ? $"Visit {visit.Status.ToLower()} and the visitor was emailed."
                    : $"Visit {visit.Status.ToLower()}, but the email could not be sent.",
                emailSent
            });
        }
    }

    public class VisitRequest
    {
        [Required]
        public DateTime VisitDate { get; set; }
        public string? Purpose { get; set; }
        public string? Notes { get; set; }
    }

    public class ApproveRequest
    {
        public string Status { get; set; }
    }
}
