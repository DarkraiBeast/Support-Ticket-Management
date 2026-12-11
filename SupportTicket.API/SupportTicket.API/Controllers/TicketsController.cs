using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTicket.API.Data;
using SupportTicket.API.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace SupportTicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/tickets?page=1&pageSize=10&status=Open
        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> GetTickets(
     string? status,
     int page = 1,
     int pageSize = 10,
     bool mine = false)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            if (page < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest(new { message = "Invalid pagination values." });

            // Dashboard: all tickets.
            // My Tickets: only tickets created by the logged-in user.
            IQueryable<Ticket> query = _context.Tickets;

            if (mine)
            {
                query = query.Where(t => t.CreatedBy == userId);
            }

            // Summary is calculated before applying the status filter.
            var totalTickets = await query.CountAsync();
            var openTickets = await query.CountAsync(t => t.Status == "Open");
            var inProgressTickets = await query.CountAsync(t => t.Status == "InProgress");
            var closedTickets = await query.CountAsync(t => t.Status == "Closed");

            var filteredQuery = query;

            if (!string.IsNullOrWhiteSpace(status))
            {
                var allowedStatuses = new[] { "Open", "InProgress", "Closed" };

                if (!allowedStatuses.Contains(status))
                    return BadRequest(new { message = "Invalid ticket status." });

                filteredQuery = filteredQuery.Where(t => t.Status == status);
            }

            var totalCount = await filteredQuery.CountAsync();

            var items = await filteredQuery
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Description,
                    t.Status,
                    t.CreatedAt,
                    t.UpdatedAt,
                    OwnerName = t.Creator != null ? t.Creator.FullName : "",
                    IsOwner = t.CreatedBy == userId
                })
                .ToListAsync();

            return Ok(new
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Summary = new
                {
                    TotalTickets = totalTickets,
                    OpenTickets = openTickets,
                    InProgressTickets = inProgressTickets,
                    ClosedTickets = closedTickets
                }
            });
        }

        // GET: api/tickets/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTicket(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Creator)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return NotFound(new { message = "Ticket not found." });

            if (!User.IsInRole("Admin"))
            {
                var userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (ticket.CreatedBy != userId)
                    return NotFound(new { message = "Ticket not found." });
            }

            return Ok(new
            {
                ticket.Id,
                ticket.Title,
                ticket.Description,
                ticket.Status,
                ticket.CreatedBy,
                CreatedByName = ticket.Creator?.FullName ?? "",
                ticket.CreatedAt,
                ticket.UpdatedAt
            });
        }

        // POST: api/tickets
        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequest request)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var now = DateTime.UtcNow;

            var ticket = new Ticket
            {
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                Status = "Open",
                CreatedBy = userId,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetTicket),
                new { id = ticket.Id },
                ticket);
        }

        // PUT: api/tickets/1
        [HttpPut("{id:int}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> UpdateTicket(
            int id,
            [FromBody] UpdateTicketRequest request)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null || ticket.CreatedBy != userId)
                return NotFound(new { message = "Ticket not found." });

            if (ticket.Status != "Open")
            {
                return BadRequest(new
                {
                    message = "Only Open tickets can be edited."
                });
            }

            ticket.Title = request.Title.Trim();
            ticket.Description = request.Description.Trim();
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Ticket updated successfully."
            });
        }

        // PUT: api/tickets/1/status
        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTicketStatus(
            int id,
            [FromBody] UpdateTicketStatusRequest request)
        {
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return NotFound(new { message = "Ticket not found." });

            var allowedStatuses = new[]
            {
                "Open", "InProgress", "Closed"
            };

            if (!allowedStatuses.Contains(request.Status))
            {
                return BadRequest(new
                {
                    message = "Status must be Open, InProgress, or Closed."
                });
            }

            ticket.Status = request.Status;
            ticket.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Ticket status updated successfully.",
                ticket.Id,
                ticket.Status,
                ticket.UpdatedAt
            });
        }
    }

    // Request models
    public class CreateTicketRequest
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateTicketRequest
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateTicketStatusRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
