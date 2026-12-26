using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class TicketReply
{
    public int TicketReplyId { get; set; }

    public int SupportTicketId { get; set; }

    public SupportTicket SupportTicket { get; set; } = null!;

    [Required]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string AuthorRole { get; set; } = string.Empty;

    [Required]
    public string Text { get; set; } = string.Empty;

    public DateTime DateSent { get; set; } = DateTime.Now;
}