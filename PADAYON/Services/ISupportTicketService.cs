using PADAYON.Models;

namespace PADAYON.Services;

public interface ISupportTicketService
{
    Task<IReadOnlyList<SupportTicketResponse>> GetForStudentAsync(string studentId, CancellationToken cancellationToken);
    Task<SupportTicketResponse?> GetForStudentByIdAsync(int ticketId, string studentId, CancellationToken cancellationToken);
    Task<IReadOnlyList<SupportTicketResponse>> GetOpenQueueAsync(string role, CancellationToken cancellationToken);
    Task<IReadOnlyList<SupportTicketResponse>> GetResolvedAsync(CancellationToken cancellationToken);
    Task<SupportTicketResponse> CreateAsync(string studentId, SupportTicketRequest request, CancellationToken cancellationToken);
    Task<bool> ReplyAsync(int ticketId, string stage, string authorName, string text, CancellationToken cancellationToken);
    Task<bool> EscalateAsync(int ticketId, string authorName, string note, CancellationToken cancellationToken);
    Task<bool> ResolveAsync(int ticketId, string stage, CancellationToken cancellationToken);
}
