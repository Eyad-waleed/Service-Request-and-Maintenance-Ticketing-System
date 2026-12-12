using System.ComponentModel.DataAnnotations;

namespace Service_Request_and_Maintenance_Ticketing_System.Model;

public class Notification
{
    public int Id { get; set; }

    // The user who receives the notification
    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    // The ticket the notification is about (optional)
    public int? TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    [Required]
    [StringLength(300)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
