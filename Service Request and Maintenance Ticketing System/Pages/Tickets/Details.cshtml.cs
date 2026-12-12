using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Tickets;

[Authorize(Roles = "SupportAgent,Administrator")]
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

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var currentUserId = _userManager.GetUserId(User);
        if (currentUserId is null)
            return Challenge();

        var ticket = await GetAccessibleTicketsQuery(currentUserId)
            .Include(item => item.Category)
            .Include(item => item.Requester)
            .Include(item => item.Comments)
                .ThenInclude(comment => comment.Author)
            .Include(item => item.StatusHistory)
                .ThenInclude(history => history.ChangedBy)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (ticket is null)
            return NotFound();

        Ticket = ticket;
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