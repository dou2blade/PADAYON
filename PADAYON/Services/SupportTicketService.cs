using Microsoft.EntityFrameworkCore;
using PADAYON.Data;
using PADAYON.Models;

namespace PADAYON.Services;

public sealed class SupportTicketService(PadayonContext context) : ISupportTicketService
{
    public async Task<IReadOnlyList<SupportTicketResponse>> GetForStudentAsync(
        string studentId, CancellationToken cancellationToken)
    {
        var tickets = await QueryTickets()
            .Where(ticket => ticket.StudentId == studentId)
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ToListAsync(cancellationToken);
        return tickets.Select(ToResponse).ToList();
    }

    public async Task<SupportTicketResponse?> GetForStudentByIdAsync(
        int ticketId, string studentId, CancellationToken cancellationToken)
    {
        var ticket = await QueryTickets()
            .FirstOrDefaultAsync(
                item => item.Id == ticketId && item.StudentId == studentId,
                cancellationToken);
        return ticket is null ? null : ToResponse(ticket);
    }

    public async Task<IReadOnlyList<SupportTicketResponse>> GetOpenQueueAsync(
        string role, CancellationToken cancellationToken)
    {
        var stage = role == "Registrar" ? "REGISTRAR" : "CCIS_ADMIN";
        var tickets = await QueryTickets()
            .Where(ticket => ticket.Status == "OPEN" && ticket.Stage == stage)
            .OrderBy(ticket => ticket.CreatedAt)
            .ToListAsync(cancellationToken);
        return tickets.Select(ToResponse).ToList();
    }

    public async Task<IReadOnlyList<SupportTicketResponse>> GetResolvedAsync(CancellationToken cancellationToken)
    {
        var tickets = await QueryTickets()
            .Where(ticket => ticket.Status == "RESOLVED")
            .OrderByDescending(ticket => ticket.ResolvedAt)
            .ToListAsync(cancellationToken);
        return tickets.Select(ToResponse).ToList();
    }

    public async Task<SupportTicketResponse> CreateAsync(
        string studentId, SupportTicketRequest request, CancellationToken cancellationToken)
    {
        var student = await context.Users
            .FirstAsync(user => user.Id == studentId && user.StudentNumber != null, cancellationToken);
        var ticket = new SupportTicket
        {
            StudentId = student.Id,
            Category = request.Category.Trim(),
            Subject = request.Subject.Trim(),
            Message = request.Message.Trim(),
            CreatedAt = DateTimeOffset.UtcNow,
            Student = student
        };
        context.SupportTickets.Add(ticket);
        await context.SaveChangesAsync(cancellationToken);
        return ToResponse(ticket);
    }

    public async Task<bool> ReplyAsync(
        int ticketId, string stage, string authorName, string text, CancellationToken cancellationToken)
    {
        var ticket = await context.SupportTickets
            .FirstOrDefaultAsync(item =>
                item.Id == ticketId && item.Status == "OPEN" && item.Stage == stage,
                cancellationToken);
        if (ticket is null)
        {
            return false;
        }

        ticket.Replies.Add(new SupportTicketReply
        {
            AuthorName = authorName,
            Text = text.Trim(),
            SentAt = DateTimeOffset.UtcNow
        });
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> EscalateAsync(
        int ticketId, string authorName, string note, CancellationToken cancellationToken)
    {
        var ticket = await context.SupportTickets
            .FirstOrDefaultAsync(item =>
                item.Id == ticketId && item.Status == "OPEN" && item.Stage == "CCIS_ADMIN",
                cancellationToken);
        if (ticket is null)
        {
            return false;
        }

        ticket.Stage = "REGISTRAR";
        ticket.Replies.Add(new SupportTicketReply
        {
            AuthorName = authorName,
            Text = $"Escalated to Registrar: {(string.IsNullOrWhiteSpace(note) ? "Requires registrar action." : note.Trim())}",
            SentAt = DateTimeOffset.UtcNow
        });
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ResolveAsync(int ticketId, string stage, CancellationToken cancellationToken)
    {
        var ticket = await context.SupportTickets
            .FirstOrDefaultAsync(item =>
                item.Id == ticketId && item.Status == "OPEN" && item.Stage == stage,
                cancellationToken);
        if (ticket is null)
        {
            return false;
        }

        ticket.Status = "RESOLVED";
        ticket.ResolvedAt = DateTimeOffset.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private IQueryable<SupportTicket> QueryTickets() =>
        context.SupportTickets.AsNoTracking()
            .Include(ticket => ticket.Student)
            .Include(ticket => ticket.Replies);

    private static SupportTicketResponse ToResponse(SupportTicket ticket) =>
        new(
            ticket.Id,
            ticket.Category,
            ticket.Subject,
            ticket.Message,
            ticket.Stage,
            ticket.Status,
            ticket.Student.Email ?? string.Empty,
            FormatFullName(ticket.Student),
            ticket.Student.StudentNumber,
            ticket.CreatedAt,
            ticket.ResolvedAt,
            ticket.Replies.OrderBy(reply => reply.SentAt)
                .Select(reply => new TicketReplyResponse(
                    reply.Id, reply.AuthorName, reply.Text, reply.SentAt))
                .ToList());

    public static string FormatFullName(AppUser user) =>
        string.Join(' ', new[] { user.FirstName, user.MiddleName, user.LastName }
            .Where(name => !string.IsNullOrWhiteSpace(name)));
}
