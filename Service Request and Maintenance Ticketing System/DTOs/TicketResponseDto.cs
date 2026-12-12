namespace Service_Request_and_Maintenance_Ticketing_System.DTOs;

/// <summary>
/// DTO for returning ticket information to the user/UI.
/// Contains all ticket details but in a simplified, safe format.
/// </summary>
public class TicketResponseDto
{
    // Core ticket information
    public int Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Category (just the name, not the entire object)
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    // Priority and Status
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    // Additional info
    public string? Location { get; set; }

    // Timestamps
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    // Resolution details
    public string? ResolutionSummary { get; set; }

    // User information (just names, not full objects or passwords)
    public string RequesterName { get; set; } = string.Empty;
    public string? AssignedAgentName { get; set; }

    // Counts (instead of full collections)
    public int CommentCount { get; set; }
    public int AttachmentCount { get; set; }
}