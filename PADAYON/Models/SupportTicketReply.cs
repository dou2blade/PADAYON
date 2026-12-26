using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class SupportTicketReply
{
    public int Id { get; set; }

    public int SupportTicketId { get; set; }

    public SupportTicket Ticket { get; set; } = null!;

    [Required, StringLength(150)]
    public string AuthorName { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Text { get; set; } = string.Empty;

    public DateTimeOffset SentAt { get; set; }
}
