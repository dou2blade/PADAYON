using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class SupportTicket
{
    public int Id { get; set; }

    [Required]
    public string StudentId { get; set; } = string.Empty;

    public AppUser Student { get; set; } = null!;

    [Required, StringLength(80)]
    public string Category { get; set; } = "Support";

    [Required, StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Message { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Stage { get; set; } = "CCIS_ADMIN";

    [Required, StringLength(20)]
    public string Status { get; set; } = "OPEN";

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? ResolvedAt { get; set; }

    public ICollection<SupportTicketReply> Replies { get; set; } = new List<SupportTicketReply>();
}
