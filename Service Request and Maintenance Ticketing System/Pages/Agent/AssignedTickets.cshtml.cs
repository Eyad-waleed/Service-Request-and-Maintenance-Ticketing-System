using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Agent;

[Authorize(Roles = "SupportAgent,Administrator")]
public class AssignedTicketsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AssignedTicketsModel(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IList<Ticket> Tickets { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);

        var query = _context.Tickets
            .Include(ticket => ticket.Category)
            .Include(ticket => ticket.Requester)
            .AsQueryable();

        if (!User.IsInRole("Administrator"))
        {
            query = query.Where(ticket => ticket.AssignedAgentId == userId);
        }

        Tickets = await query
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ToListAsync();
    }
}