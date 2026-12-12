using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Admin;

[Authorize(Roles = "Administrator")]
public class TicketsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TicketsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Priority { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? AssignedAgentId { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? FromDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? ToDate { get; set; }

    public IList<Ticket> Tickets { get; private set; } = [];
    public IList<SelectListItem> Categories { get; private set; } = [];
    public IList<SelectListItem> Agents { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Categories = await _context.TicketCategory
            .OrderBy(category => category.Name)
            .Select(category => new SelectListItem(category.Name, category.Id.ToString()))
            .ToListAsync();

        var supportAgents = await _userManager.GetUsersInRoleAsync("SupportAgent");
        Agents = supportAgents
            .Where(agent => agent.IsActive)
            .OrderBy(agent => agent.FullName)
            .Select(agent => new SelectListItem(agent.FullName, agent.Id))
            .ToList();

        var query = _context.Tickets
            .Include(ticket => ticket.Category)
            .Include(ticket => ticket.Requester)
            .Include(ticket => ticket.AssignedAgent)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var search = Search.Trim();
            query = query.Where(ticket => ticket.TicketNumber.Contains(search) ||
                ticket.Subject.Contains(search) || ticket.Description.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(Status))
            query = query.Where(ticket => ticket.Status == Status);
        if (CategoryId.HasValue)
            query = query.Where(ticket => ticket.CategoryId == CategoryId.Value);
        if (!string.IsNullOrWhiteSpace(Priority))
            query = query.Where(ticket => ticket.Priority == Priority);
        if (!string.IsNullOrWhiteSpace(AssignedAgentId))
            query = query.Where(ticket => ticket.AssignedAgentId == AssignedAgentId);
        if (FromDate.HasValue)
        {
            var fromDate = FromDate.Value.Date;
            query = query.Where(ticket => ticket.CreatedAt >= fromDate);
        }
        if (ToDate.HasValue)
        {
            var endExclusive = ToDate.Value.Date.AddDays(1);
            query = query.Where(ticket => ticket.CreatedAt < endExclusive);
        }

        Tickets = await query.OrderByDescending(ticket => ticket.CreatedAt).ToListAsync();
    }
}
