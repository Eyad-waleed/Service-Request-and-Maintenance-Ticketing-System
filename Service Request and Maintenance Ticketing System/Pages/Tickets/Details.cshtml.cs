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

    public DetailsModel(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public Ticket Ticket { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var ticket = await _context.Tickets
            .Include(item => item.Category)
            .Include(item => item.Requester)
            .Include(item => item.Comments)
                .ThenInclude(comment => comment.Author)
            .Include(item => item.StatusHistory)
                .ThenInclude(history => history.ChangedBy)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (ticket is null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        var canViewAllTickets = User.IsInRole("Administrator") || User.IsInRole("SupportAgent");

        if (!canViewAllTickets && ticket.RequesterId != currentUserId)
        {
            return Forbid();
        }

        Ticket = ticket;
        return Page();
    }
}