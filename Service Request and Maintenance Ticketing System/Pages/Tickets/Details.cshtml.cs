using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Tickets;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;

    public DetailsModel(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment environment)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
    }

    public Ticket Ticket { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        if (currentUserId is null)
            return Challenge();

        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.TicketNumber == id);

        if (ticket is null && int.TryParse(id, out var ticketId))
            ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket is null)
            return NotFound();

        var canViewTicket =
            User.IsInRole("Administrator") ||
            ticket.RequesterId == currentUserId ||
            (User.IsInRole("SupportAgent") && ticket.AssignedAgentId == currentUserId);

        if (!canViewTicket)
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
        return Page();
    }

    public async Task<IActionResult> OnGetAttachmentAsync(int id, int attachmentId)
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

        return PhysicalFile(filePath, "application/octet-stream", downloadFileName);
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