using System.ComponentModel.DataAnnotations;

namespace Service_Request_and_Maintenance_Ticketing_System.Model;

public class Ticket
{
    public int Id { get; set; }

    
    [Required]
    [StringLength(50)]
    [Display(Name = "Ticket Number")]
    public string TicketNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 5)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }

    public TicketCategory? Category { get; set; }

    [Required]
    public string RequesterId { get; set; } = string.Empty;

    public ApplicationUser? Requester { get; set; }

    public string? AssignedAgentId { get; set; }

    public ApplicationUser? AssignedAgent { get; set; }

    [Required]
    [StringLength(20)]
    public string Priority { get; set; } = "Medium";

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Open";

    [StringLength(2000)]
    public string? ResolutionSummary { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    public ICollection<TicketComment> Comments { get; set; } = [];
    public ICollection<TicketAttachment> Attachments { get; set; } = [];
    public ICollection<TicketStatusHistory> StatusHistory { get; set; } = [];
}