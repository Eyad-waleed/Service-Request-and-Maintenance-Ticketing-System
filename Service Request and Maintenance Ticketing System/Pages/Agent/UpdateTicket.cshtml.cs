using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Agent;

[Authorize(Roles = "SupportAgent,Administrator")]
public class UpdateTicketModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UpdateTicketModel(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public Ticket Ticket { get; private set; } = default!;

    [BindProperty]
    public string Status { get; set; } = string.Empty;

    [BindProperty]
    public string? ResolutionSummary { get; set; }

    [BindProperty]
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

        var userId = _userManager.GetUserId(User)!;
        var oldStatus = Ticket.Status;

        Ticket.Status = Status;
        Ticket.ResolutionSummary = ResolutionSummary;
        Ticket.UpdatedAt = DateTime.UtcNow;

        if (Status == "Resolved" && Ticket.ResolvedAt is null)
        {
            Ticket.ResolvedAt = DateTime.UtcNow;
        }

        if (!string.Equals(oldStatus, Status, StringComparison.OrdinalIgnoreCase))
        {
            _context.TicketStatusHistories.Add(new TicketStatusHistory
            {
                TicketId = Ticket.Id,
                OldStatus = oldStatus,
                NewStatus = Status,
                ChangedById = userId,
                Note = InternalNote
            });
        }

        if (!string.IsNullOrWhiteSpace(InternalNote))
        {
            _context.TicketComments.Add(new TicketComment
            {
                TicketId = Ticket.Id,
                AuthorId = userId,
                Message = InternalNote,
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