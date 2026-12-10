using System.ComponentModel.DataAnnotations;

namespace Service_Request_and_Maintenance_Ticketing_System.DTOs;

/// <summary>
/// DTO for creating a new ticket.
/// Only contains information the REQUESTER provides.
/// </summary>
public class CreateTicketDto
{
    [Required(ErrorMessage = "Subject is required")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Subject must be between 3 and 150 characters")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(2000, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 2000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Priority is required")]
    [RegularExpression("^(Low|Medium|High|Urgent)$", ErrorMessage = "Invalid priority")]
    public string Priority { get; set; } = "Medium";

    [StringLength(500, ErrorMessage = "Location cannot exceed 500 characters")]
    public string? Location { get; set; }
}