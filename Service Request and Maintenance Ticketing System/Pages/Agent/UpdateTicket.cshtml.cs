using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;
using Service_Request_and_Maintenance_Ticketing_System.Services;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Agent;

[Authorize(Roles = "SupportAgent,Administrator")]
public class UpdateTicketModel : PageModel
{
    private static readonly string[] ValidStatuses =
    [
        "Open",
        "In Progress",
        "Waiting for Requester",
        "Resolved",
        "Closed"
    ];

    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly INotificationService _notifications;

    public UpdateTicketModel(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        INotificationService notifications)
    {
        _context = context;
        _userManager = userManager;
        _notifications = notifications;
    }

    public Ticket Ticket { get; private set; } = default!;

    [BindProperty]
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = string.Empty;

    [BindProperty]
    [StringLength(2000)]
    public string? ResolutionSummary { get; set; }

    [BindProperty]
    [StringLength(2000)]
    public string? InternalNote { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await LoadTicketAsync(id))
        {
            return NotFound();
        }

        Status = Ticket.Status;
        ResolutionSummary = Ticket.ResolutionSummary;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!await LoadTicketAsync(id))
        {
            return NotFound();
        }

        if (!ValidStatuses.Contains(Status))
        {
            ModelState.AddModelError(nameof(Status), "Select a valid ticket status.");
        }

        if ((Status == "Resolved" || Status == "Closed") && string.IsNullOrWhiteSpace(ResolutionSummary))
        {
            ModelState.AddModelError(nameof(ResolutionSummary),
                "Please enter a resolution summary when setting status to Resolved or Closed.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = _userManager.GetUserId(User);
        if (userId is null)
            return Challenge();

        var oldStatus = Ticket.Status;
        var now = DateTime.UtcNow;
        var trimmedResolution = string.IsNullOrWhiteSpace(ResolutionSummary) ? null : ResolutionSummary.Trim();
        var trimmedNote = string.IsNullOrWhiteSpace(InternalNote) ? null : InternalNote.Trim();

        Ticket.Status = Status;
        Ticket.ResolutionSummary = trimmedResolution;
        Ticket.UpdatedAt = now;

        if (Status == "Resolved" && Ticket.ResolvedAt is null)
        {
            Ticket.ResolvedAt = now;
        }

        if (!string.Equals(oldStatus, Status, StringComparison.OrdinalIgnoreCase))
        {
            _context.TicketStatusHistories.Add(new TicketStatusHistory
            {
                TicketId = Ticket.Id,
                OldStatus = oldStatus,
                NewStatus = Status,
                ChangedById = userId,
                ChangedAt = now,
                Note = null
            });

            if (Status == "Resolved")
            {
                _context.TicketStatusHistories.Add(new TicketStatusHistory
                {
                    TicketId = Ticket.Id,
                    OldStatus = "Resolved",
                    NewStatus = "Waiting for Requester",
                    ChangedById = userId,
                    ChangedAt = now.AddSeconds(1),
                    Note = "Waiting for the requester to confirm the resolution or reopen the ticket."
                });
            }

            if (!string.IsNullOrEmpty(Ticket.RequesterId) && Ticket.RequesterId != userId)
            {
                var notificationMessage = Status == "Resolved"
                    ? $"Your ticket {Ticket.TicketNumber} status changed from {oldStatus} to Resolved. Please confirm the resolution or reopen the ticket."
                    : $"Your ticket {Ticket.TicketNumber} status changed from {oldStatus} to {Status}.";

                _notifications.Add(Ticket.RequesterId, Ticket.Id, notificationMessage);
            }
        }

        if (trimmedNote is not null)
        {
            _context.TicketComments.Add(new TicketComment
            {
                TicketId = Ticket.Id,
                AuthorId = userId,
                Message = trimmedNote,
                IsInternal = true
            });
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("/Tickets/Details", new { id = Ticket.Id });
    }

    private async Task<bool> LoadTicketAsync(int id)
    {
        var query = _context.Tickets
            .Include(ticket => ticket.Category)
            .Include(ticket => ticket.Requester)
            .AsQueryable();
        if (!User.IsInRole("Administrator"))
        {
            var currentUserId = _userManager.GetUserId(User);
            if (currentUserId is null)
                return false;

            query = query.Where(ticket => ticket.AssignedAgentId == currentUserId);
        }

        Ticket = await query.FirstOrDefaultAsync(ticket => ticket.Id == id) ?? default!;
        return Ticket is not null;
    }
}