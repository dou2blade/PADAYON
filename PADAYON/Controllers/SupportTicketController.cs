using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Controllers;

[Authorize]
public class SupportTicketController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public SupportTicketController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpPost]
    [Authorize(Roles = "Student")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return Unauthorized();

        var email = user.Email ?? user.UserName ?? "Unknown";

        var ticket = new SupportTicket
        {
            TicketCode = "TKT-" + Guid.NewGuid().ToString("N")[..20],
            StudentId = user.Id,
            StudentEmail = email,
            StudentName = email,
            StudentNumber = string.Empty,
            College = string.Empty,
            Category = request.Category.Trim(),
            Subject = request.Subject.Trim(),
            Message = request.Message.Trim(),
            Stage = "CCIS_ADMIN",
            Status = "OPEN",
            DateCreated = DateTime.Now
        };

        _context.SupportTickets.Add(ticket);
        await _context.SaveChangesAsync();

            return Json(new
        {
            ticket.SupportTicketId,
            ticket.TicketCode,
            ticket.Category,
            ticket.Subject,
            ticket.Message,
            ticket.Status,
            ticket.DateCreated
        });
    }

    [HttpGet]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> MyTickets()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return Unauthorized();

        var tickets = await _context.SupportTickets
            .Where(t => t.StudentId == user.Id)
            .Include(t => t.Replies)
            .OrderByDescending(t => t.DateCreated)
            .ToListAsync();

        return Json(tickets);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Active()
    {
        var stage = User.IsInRole("Admin") ? "CCIS_ADMIN" : "REGISTRAR";

        var tickets = await _context.SupportTickets
            .Where(t => t.Status == "OPEN" && t.Stage == stage)
            .OrderByDescending(t => t.DateCreated)
            .Select(t => new
            {
                t.SupportTicketId,
                t.TicketCode,
                t.StudentName,
                t.StudentNumber,
                t.StudentEmail,
                t.College,
                t.Category,
                t.Subject,
                t.Message,
                t.Stage,
                t.Status,
                t.DateCreated,
                t.DateResolved,
                Replies = t.Replies.OrderBy(r => r.DateSent).Select(r => new
                {
                    r.Author,
                    r.AuthorRole,
                    r.Text,
                    r.DateSent
                })
            })
            .ToListAsync();

        return Json(tickets);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Archived()
    {
        var stage = User.IsInRole("Admin") ? "CCIS_ADMIN" : "REGISTRAR";

        var tickets = await _context.SupportTickets
            .Where(t => t.Status == "RESOLVED" && t.Stage == stage)
            .OrderByDescending(t => t.DateResolved)
            .Select(t => new
            {
                t.SupportTicketId,
                t.TicketCode,
                t.StudentName,
                t.StudentNumber,
                t.StudentEmail,
                t.College,
                t.Category,
                t.Subject,
                t.Message,
                t.Stage,
                t.Status,
                t.DateCreated,
                t.DateResolved,
                Replies = t.Replies.OrderBy(r => r.DateSent).Select(r => new
                {
                    r.Author,
                    r.AuthorRole,
                    r.Text,
                    r.DateSent
                })
            })
            .ToListAsync();

        return Json(tickets);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int id, [FromBody] TicketReplyRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var stage = User.IsInRole("Admin") ? "CCIS_ADMIN" : "REGISTRAR";

        var ticket = await _context.SupportTickets
            .FirstOrDefaultAsync(t =>
                t.SupportTicketId == id &&
                t.Status == "OPEN" &&
                t.Stage == stage);

        if (ticket == null)
            return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var reply = new TicketReply
        {
            SupportTicketId = ticket.SupportTicketId,
            Author = user.Email ?? user.UserName ?? "Staff",
            AuthorRole = stage == "CCIS_ADMIN" ? "CCIS Admin" : "Registrar",
            Text = request.Text.Trim(),
            DateSent = DateTime.Now
        };

        _context.TicketReplies.Add(reply);
        await _context.SaveChangesAsync();

        return Json(new
        {
            reply.TicketReplyId,
            reply.Author,
            reply.AuthorRole,
            reply.Text,
            reply.DateSent
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Escalate(int id, [FromBody] TicketReplyRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var ticket = await _context.SupportTickets
            .FirstOrDefaultAsync(t =>
                t.SupportTicketId == id &&
                t.Status == "OPEN" &&
                t.Stage == "CCIS_ADMIN");

        if (ticket == null)
            return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        ticket.Stage = "REGISTRAR";

        _context.TicketReplies.Add(new TicketReply
        {
            SupportTicketId = ticket.SupportTicketId,
            Author = user.Email ?? user.UserName ?? "Staff",
            AuthorRole = "CCIS Admin",
            Text = "Escalated to Registrar: " +
                (string.IsNullOrWhiteSpace(request.Text)
                    ? "Requires registrar action."
                    : request.Text.Trim()),
            DateSent = DateTime.Now
        });

        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resolve(int id)
    {
        var stage = User.IsInRole("Admin") ? "CCIS_ADMIN" : "REGISTRAR";

        var ticket = await _context.SupportTickets
            .FirstOrDefaultAsync(t =>
                t.SupportTicketId == id &&
                t.Status == "OPEN" &&
                t.Stage == stage);

        if (ticket == null)
            return NotFound();

        ticket.Status = "RESOLVED";
        ticket.DateResolved = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok();
    }
}

public class CreateTicketRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    public string Message { get; set; } = string.Empty;
}

public class TicketReplyRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    public string Text { get; set; } = string.Empty;
}

