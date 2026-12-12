using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Tickets;

[Authorize]
public class MyRequestsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public MyRequestsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Priority { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? FromDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? ToDate { get; set; }

    public IList<Ticket> Tickets { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {
        var requesterId = _userManager.GetUserId(User);
        if (requesterId is null)
            return Challenge();

        var query = _context.Tickets
            .Where(ticket => ticket.RequesterId == requesterId)
            .Include(ticket => ticket.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Status))
            query = query.Where(ticket => ticket.Status == Status);
        if (CategoryId.HasValue)
            query = query.Where(ticket => ticket.CategoryId == CategoryId.Value);
        if (!string.IsNullOrWhiteSpace(Priority))
            query = query.Where(ticket => ticket.Priority == Priority);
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
        return Page();
    }
}
