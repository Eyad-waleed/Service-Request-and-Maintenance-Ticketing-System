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
    private readonly ITicketAssignmentService _assignmentService;

    public AssignModel(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        ITicketAssignmentService assignmentService)
    {
        _context = context;
        _userManager = userManager;
        _assignmentService = assignmentService;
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

        var adminId = _userManager.GetUserId(User);
        if (adminId is null)
            return Challenge();

        var result = await _assignmentService.AssignAgentAsync(Ticket, AgentId, adminId);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return Page();
        }

        TempData["StatusMessage"] = result.Message;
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
        Agents = await _assignmentService.GetActiveAgentsAsync();

        return true;
    }
}
