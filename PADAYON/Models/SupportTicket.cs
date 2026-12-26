using System.ComponentModel.DataAnnotations;

namespace PADAYON.Models;

public class SupportTicket
{
    public int SupportTicketId { get; set; }

    [Required]
    [StringLength(30)]
    public string TicketCode { get; set; } = string.Empty;

    [Required]
    public string StudentId { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string StudentEmail { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string StudentName { get; set; } = string.Empty;

    [StringLength(50)]
    public string StudentNumber { get; set; } = string.Empty;

    [StringLength(50)]
    public string College { get; set; } = "CCIS";

    [Required]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Stage { get; set; } = "CCIS_ADMIN";

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "OPEN";

    public DateTime DateCreated { get; set; } = DateTime.Now;

    public DateTime? DateResolved { get; set; }

    public ICollection<TicketReply> Replies { get; set; } = new List<TicketReply>();
}