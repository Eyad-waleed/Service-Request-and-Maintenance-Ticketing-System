using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;
using Service_Request_and_Maintenance_Ticketing_System.Services;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Admin;

// Only the Administrator can assign or reassign a ticket
[Authorize(Roles = "Administrator")]
public class AssignModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly INotificationService _notifications;

    public AssignModel(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        INotificationService notifications)
    {
        _context = context;
        _userManager = userManager;
        _notifications = notifications;
    }

    public Ticket Ticket { get; private set; } = default!;
    public List<ApplicationUser> Agents { get; private set; } = new();

    [BindProperty]
    public string? AgentId { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await LoadAsync(id))
            return NotFound();

        AgentId = Ticket.AssignedAgentId;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!await LoadAsync(id))
            return NotFound();

        // 1. The ticket must not be closed
        if (Ticket.Status == "Closed")
        {
            ModelState.AddModelError(string.Empty, "A closed ticket cannot be assigned.");
            return Page();
        }

        // 2. An agent must be chosen
        if (string.IsNullOrEmpty(AgentId))
        {
            ModelState.AddModelError(string.Empty, "Please choose an agent.");
            return Page();
        }

        // 3. The chosen user must be an ACTIVE support agent
        //    (checked on the server, the dropdown alone is not enough)
        var agent = await _userManager.FindByIdAsync(AgentId);
        if (agent is null || !agent.IsActive || !await _userManager.IsInRoleAsync(agent, "SupportAgent"))
        {
            ModelState.AddModelError(string.Empty, "The selected user is not an active support agent.");
            return Page();
        }

        // 4. It must be a different agent
        if (Ticket.AssignedAgentId == agent.Id)
        {
            ModelState.AddModelError(string.Empty, "The ticket is already assigned to this agent.");
            return Page();
        }

        var adminId = _userManager.GetUserId(User)!;
        var previousAgentId = Ticket.AssignedAgentId;

        // 5. Assign
        Ticket.AssignedAgentId = agent.Id;
        Ticket.UpdatedAt = DateTime.UtcNow;

        // 6. Write it in the ticket history (the status stays the same, the note explains it)
        _context.TicketStatusHistories.Add(new TicketStatusHistory
        {
            TicketId = Ticket.Id,
            OldStatus = Ticket.Status,
            NewStatus = Ticket.Status,
            ChangedById = adminId,
            Note = previousAgentId is null
                ? $"Assigned to {agent.FullName}."
                : $"Reassigned to {agent.FullName}."
        });

        // 7. Notifications: new agent, requester, and the previous agent (if any)
        _notifications.Add(agent.Id, Ticket.Id,
            $"Ticket {Ticket.TicketNumber} was assigned to you.");
        _notifications.Add(Ticket.RequesterId, Ticket.Id,
            $"Your ticket {Ticket.TicketNumber} was assigned to {agent.FullName}.");
        if (previousAgentId is not null)
        {
            _notifications.Add(previousAgentId, Ticket.Id,
                $"Ticket {Ticket.TicketNumber} was reassigned to another agent.");
        }

        // 8. One save: the assignment, the history and the notifications are saved together
        await _context.SaveChangesAsync();

        TempData["StatusMessage"] = $"Ticket {Ticket.TicketNumber} was assigned to {agent.FullName}.";
        return RedirectToPage("/Admin/Tickets");
    }

    private async Task<bool> LoadAsync(int id)
    {
        var ticket = await _context.Tickets
            .Include(item => item.Category)
            .Include(item => item.Requester)
            .Include(item => item.AssignedAgent)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (ticket is null)
            return false;

        Ticket = ticket;

        var agents = await _userManager.GetUsersInRoleAsync("SupportAgent");
        Agents = agents
            .Where(agent => agent.IsActive)
            .OrderBy(agent => agent.FullName)
            .ToList();

        return true;
    }
}
