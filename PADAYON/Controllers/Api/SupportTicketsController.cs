using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PADAYON.Models;
using PADAYON.Services;

namespace PADAYON.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/tickets")]
public class SupportTicketsController(
    ISupportTicketService ticketService,
    UserManager<AppUser> userManager) : ControllerBase
{
    [HttpGet("mine")]
    [Authorize(Roles = "Student")]
    [EndpointSummary("List the signed-in student's support tickets")]
    public async Task<ActionResult<IReadOnlyList<SupportTicketResponse>>> GetMine(
        CancellationToken cancellationToken) =>
        Ok(await ticketService.GetForStudentAsync(userManager.GetUserId(User)!, cancellationToken));

    [HttpGet("{ticketId:int}")]
    [Authorize(Roles = "Student")]
    [EndpointSummary("Get one support ticket owned by the signed-in student")]
    public async Task<ActionResult<SupportTicketResponse>> GetMineById(
        int ticketId, CancellationToken cancellationToken)
    {
        var ticket = await ticketService.GetForStudentByIdAsync(
            ticketId, userManager.GetUserId(User)!, cancellationToken);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    [HttpPost]
    [Authorize(Roles = "Student")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Create a student support ticket")]
    public async Task<ActionResult<SupportTicketResponse>> Create(
        SupportTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = await ticketService.CreateAsync(
            userManager.GetUserId(User)!, request, cancellationToken);
        return CreatedAtAction(nameof(GetMineById), new { ticketId = ticket.Id }, ticket);
    }

    [HttpGet("queue")]
    [Authorize(Roles = "Admin,Registrar")]
    [EndpointSummary("List open tickets assigned to the signed-in staff role")]
    public async Task<ActionResult<IReadOnlyList<SupportTicketResponse>>> GetQueue(
        CancellationToken cancellationToken)
    {
        var role = User.IsInRole("Registrar") ? "Registrar" : "Admin";
        return Ok(await ticketService.GetOpenQueueAsync(role, cancellationToken));
    }

    [HttpGet("resolved")]
    [Authorize(Roles = "Admin,Registrar")]
    [EndpointSummary("List resolved support tickets")]
    public async Task<ActionResult<IReadOnlyList<SupportTicketResponse>>> GetResolved(
        CancellationToken cancellationToken) =>
        Ok(await ticketService.GetResolvedAsync(cancellationToken));

    [HttpPost("{ticketId:int}/replies")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Reply to an open ticket in the current staff queue")]
    public async Task<IActionResult> Reply(
        int ticketId, TicketReplyRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        var roleLabel = User.IsInRole("Registrar") ? "Registrar" : "CCIS Admin";
        var stage = User.IsInRole("Registrar") ? "REGISTRAR" : "CCIS_ADMIN";
        var author = $"{SupportTicketService.FormatFullName(user)} ({roleLabel})";
        var replied = await ticketService.ReplyAsync(ticketId, stage, author, request.Text, cancellationToken);
        return replied ? NoContent() : NotFound();
    }

    [HttpPost("{ticketId:int}/escalate")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Escalate a CCIS ticket to the Registrar")]
    public async Task<IActionResult> Escalate(
        int ticketId, TicketReplyRequest request, CancellationToken cancellationToken)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        var author = $"{SupportTicketService.FormatFullName(user)} (CCIS Admin)";
        var escalated = await ticketService.EscalateAsync(ticketId, author, request.Text, cancellationToken);
        return escalated ? NoContent() : NotFound();
    }

    [HttpPost("{ticketId:int}/resolve")]
    [Authorize(Roles = "Admin,Registrar")]
    [ValidateAntiForgeryToken]
    [EndpointSummary("Resolve an open ticket in the current staff queue")]
    public async Task<IActionResult> Resolve(int ticketId, CancellationToken cancellationToken)
    {
        var stage = User.IsInRole("Registrar") ? "REGISTRAR" : "CCIS_ADMIN";
        var resolved = await ticketService.ResolveAsync(ticketId, stage, cancellationToken);
        return resolved ? NoContent() : NotFound();
    }
}
