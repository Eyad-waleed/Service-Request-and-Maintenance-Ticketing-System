using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;
using Service_Request_and_Maintenance_Ticketing_System.Services;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Tickets;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;
    private readonly INotificationService _notifications;
    private readonly ITicketAssignmentService _assignmentService;

    public DetailsModel(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment environment,
        INotificationService notifications,
        ITicketAssignmentService assignmentService)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
        _notifications = notifications;
        _assignmentService = assignmentService;
    }

    public Ticket Ticket { get; private set; } = default!;
    public List<ApplicationUser> AvailableAgents { get; private set; } = [];

    [BindProperty]
    public string? SelectedAgentId { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        if (currentUserId is null)
            return Challenge();

        var ticket = await FindTicketByIdentifierAsync(id);
        if (ticket is null)
            return NotFound();

        if (!CanViewTicket(ticket, currentUserId))
            return Forbid();

        var detailedTicket = await _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.Requester)
            .Include(t => t.AssignedAgent)
            .Include(t => t.Comments).ThenInclude(c => c.Author)
            .Include(t => t.Attachments)
            .Include(t => t.StatusHistory).ThenInclude(h => h.ChangedBy)
            .FirstOrDefaultAsync(t => t.Id == ticket.Id);

        if (detailedTicket is null)
            return NotFound();

        Ticket = detailedTicket;

        if (User.IsInRole("Administrator"))
        {
            AvailableAgents = await _assignmentService.GetActiveAgentsAsync();
            SelectedAgentId = Ticket.AssignedAgentId;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostConfirmResolutionAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        if (currentUserId is null)
            return Challenge();

        var ticket = await FindTicketByIdentifierAsync(id);
        if (ticket is null)
            return NotFound();

        if (!CanManageResolution(ticket, currentUserId))
            return Forbid();

        if (ticket.Status != "Resolved")
        {
            ErrorMessage = "Only resolved tickets can have their resolution confirmed.";
            return RedirectToPage(new { id = ticket.Id });
        }

        var oldStatus = ticket.Status;
        var now = DateTime.UtcNow;

        ticket.Status = "Closed";
        ticket.UpdatedAt = now;
        ticket.ResolvedAt ??= now;

        _context.TicketStatusHistories.Add(new TicketStatusHistory
        {
            TicketId = ticket.Id,
            OldStatus = oldStatus,
            NewStatus = "Closed",
            ChangedById = currentUserId,
            ChangedAt = now,
            Note = "Resolution confirmed."
        });

        if (!string.IsNullOrEmpty(ticket.AssignedAgentId) && ticket.AssignedAgentId != currentUserId)
        {
            _notifications.Add(ticket.AssignedAgentId, ticket.Id,
                $"Ticket {ticket.TicketNumber} resolution was confirmed and closed.");
        }

        if (ticket.RequesterId != currentUserId)
        {
            _notifications.Add(ticket.RequesterId, ticket.Id,
                $"Your ticket {ticket.TicketNumber} has been closed.");
        }

        await _context.SaveChangesAsync();

        StatusMessage = $"Ticket {ticket.TicketNumber} resolution confirmed and ticket closed.";
        return RedirectToPage(new { id = ticket.Id });
    }

    public async Task<IActionResult> OnPostReopenAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        if (currentUserId is null)
            return Challenge();

        var ticket = await FindTicketByIdentifierAsync(id);
        if (ticket is null)
            return NotFound();

        if (!CanManageResolution(ticket, currentUserId))
            return Forbid();

        if (ticket.Status != "Resolved" && ticket.Status != "Closed")
        {
            ErrorMessage = "Only resolved or closed tickets can be reopened.";
            return RedirectToPage(new { id = ticket.Id });
        }

        var oldStatus = ticket.Status;
        var now = DateTime.UtcNow;

        ticket.Status = "Open";
        ticket.ResolvedAt = null;
        ticket.UpdatedAt = now;

        _context.TicketStatusHistories.Add(new TicketStatusHistory
        {
            TicketId = ticket.Id,
            OldStatus = oldStatus,
            NewStatus = "Open",
            ChangedById = currentUserId,
            ChangedAt = now,
            Note = "Ticket reopened."
        });

        if (!string.IsNullOrEmpty(ticket.AssignedAgentId) && ticket.AssignedAgentId != currentUserId)
        {
            _notifications.Add(ticket.AssignedAgentId, ticket.Id,
                $"Ticket {ticket.TicketNumber} was reopened.");
        }

        if (ticket.RequesterId != currentUserId)
        {
            _notifications.Add(ticket.RequesterId, ticket.Id,
                $"Your ticket {ticket.TicketNumber} was reopened.");
        }

        await _context.SaveChangesAsync();

        StatusMessage = $"Ticket {ticket.TicketNumber} has been reopened.";
        return RedirectToPage(new { id = ticket.Id });
    }

    public async Task<IActionResult> OnPostAssignAgentAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        if (currentUserId is null)
            return Challenge();

        if (!User.IsInRole("Administrator"))
            return Forbid();

        var ticket = await FindTicketByIdentifierAsync(id);
        if (ticket is null)
            return NotFound();

        var result = await _assignmentService.AssignAgentAsync(ticket, SelectedAgentId, currentUserId);
        if (result.Succeeded)
        {
            StatusMessage = result.Message;
        }
        else
        {
            ErrorMessage = result.Message;
        }

        return RedirectToPage(new { id = ticket.Id });
    }

    public async Task<IActionResult> OnGetAttachmentAsync(int id, int attachmentId, bool download = true)
    {
        var currentUserId = _userManager.GetUserId(User);
        if (currentUserId is null)
            return Challenge();

        var attachment = await GetAccessibleTicketsQuery(currentUserId)
            .Where(ticket => ticket.Id == id)
            .SelectMany(ticket => ticket.Attachments)
            .FirstOrDefaultAsync(item => item.Id == attachmentId);

        if (attachment is null)
            return NotFound();

        var uploadDirectory = Path.GetFullPath(
            Path.Combine(_environment.ContentRootPath, "App_Data", "TicketUploads"));
        var storedFileName = Path.GetFileName(attachment.StoredFileName);
        var filePath = Path.GetFullPath(Path.Combine(uploadDirectory, storedFileName));
        if (!filePath.StartsWith(uploadDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            return NotFound();

        if (!System.IO.File.Exists(filePath))
            return NotFound();

        var downloadFileName = Path.GetFileName(attachment.FileName);
        if (string.IsNullOrWhiteSpace(downloadFileName))
            downloadFileName = "attachment";

        Response.Headers.XContentTypeOptions = "nosniff";

        if (!download)
        {
            var inlineContentType = attachment.ContentType?.ToLowerInvariant() switch
            {
                "image/jpeg" => "image/jpeg",
                "image/png" => "image/png",
                "image/gif" => "image/gif",
                "image/webp" => "image/webp",
                _ => null
            };

            if (inlineContentType is not null)
                return PhysicalFile(filePath, inlineContentType);
        }

        return PhysicalFile(filePath, "application/octet-stream", downloadFileName);
    }

    private async Task<Ticket?> FindTicketByIdentifierAsync(string id)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.TicketNumber == id);

        if (ticket is null && int.TryParse(id, out var ticketId))
            ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);

        return ticket;
    }

    private bool CanViewTicket(Ticket ticket, string currentUserId)
    {
        return User.IsInRole("Administrator") ||
               ticket.RequesterId == currentUserId ||
               (User.IsInRole("SupportAgent") && ticket.AssignedAgentId == currentUserId);
    }

    private bool CanManageResolution(Ticket ticket, string currentUserId)
    {
        return User.IsInRole("Administrator") ||
               ticket.RequesterId == currentUserId;
    }

    private IQueryable<Ticket> GetAccessibleTicketsQuery(string currentUserId)
    {
        var query = _context.Tickets.AsQueryable();
        if (User.IsInRole("Administrator"))
            return query;

        var isSupportAgent = User.IsInRole("SupportAgent");
        return query.Where(ticket => ticket.RequesterId == currentUserId ||
            (isSupportAgent && ticket.AssignedAgentId == currentUserId));
    }
}
