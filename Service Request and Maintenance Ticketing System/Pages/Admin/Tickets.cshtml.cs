using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Admin;

[Authorize(Roles = "Administrator")]
public class TicketsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public TicketsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    public IList<Ticket> Tickets { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var query = _context.Tickets
            .Include(ticket => ticket.Category)
            .Include(ticket => ticket.Requester)
            .Include(ticket => ticket.AssignedAgent)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Status))
        {
            query = query.Where(ticket => ticket.Status == Status);
        }

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            var isIdSearch = int.TryParse(term.TrimStart('#'), out var ticketId);

            query = query.Where(ticket =>
                (isIdSearch && ticket.Id == ticketId) ||
                ticket.TicketNumber.Contains(term) ||
                ticket.Subject.Contains(term) ||
                ticket.Description.Contains(term) ||
                (ticket.Requester != null && (
                    (ticket.Requester.UserName != null && ticket.Requester.UserName.Contains(term)) ||
                    (ticket.Requester.Email != null && ticket.Requester.Email.Contains(term))
                )));
        }

        Tickets = await query
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ToListAsync();
    }
}