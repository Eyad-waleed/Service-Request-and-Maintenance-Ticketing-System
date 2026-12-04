using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Admin;

[Authorize(Roles = "Administrator")]
public class ReportsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public ReportsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public int TotalTickets { get; private set; }
    public int OpenTickets { get; private set; }
    public int ResolvedTickets { get; private set; }
    public int ClosedTickets { get; private set; }
    public int UnassignedTickets { get; private set; }
    public int TotalUsers { get; private set; }

    public async Task OnGetAsync()
    {
        TotalTickets = await _context.Tickets.CountAsync();
        OpenTickets = await _context.Tickets.CountAsync(ticket =>
            ticket.Status == "Open" || ticket.Status == "In Progress");

        ResolvedTickets = await _context.Tickets.CountAsync(ticket =>
            ticket.Status == "Resolved");

        ClosedTickets = await _context.Tickets.CountAsync(ticket =>
            ticket.Status == "Closed");

        UnassignedTickets = await _context.Tickets.CountAsync(ticket =>
            ticket.AssignedAgentId == null);

        TotalUsers = await _context.Users.CountAsync();
    }
}