using Microsoft.AspNetCore.Identity;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Services;

public sealed record TicketAssignmentResult(bool Succeeded, string Message);

public interface ITicketAssignmentService
{
    Task<List<ApplicationUser>> GetActiveAgentsAsync();
    Task<TicketAssignmentResult> AssignAgentAsync(Ticket ticket, string? agentId, string changedByUserId);
}

public class TicketAssignmentService : ITicketAssignmentService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly INotificationService _notifications;

    public TicketAssignmentService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        INotificationService notifications)
    {
        _context = context;
        _userManager = userManager;
        _notifications = notifications;
    }

    public async Task<List<ApplicationUser>> GetActiveAgentsAsync()
    {
        var agents = await _userManager.GetUsersInRoleAsync("SupportAgent");
        return agents
            .Where(agent => agent.IsActive)
            .OrderBy(agent => agent.FullName)
            .ToList();
    }

    public async Task<TicketAssignmentResult> AssignAgentAsync(Ticket ticket, string? agentId, string changedByUserId)
    {
        if (ticket.Status == "Closed")
        {
            return new TicketAssignmentResult(false, "A closed ticket cannot be assigned.");
        }

        if (string.IsNullOrWhiteSpace(agentId))
        {
            return new TicketAssignmentResult(false, "Please choose an agent.");
        }

        var agent = await _userManager.FindByIdAsync(agentId);
        if (agent is null || !agent.IsActive || !await _userManager.IsInRoleAsync(agent, "SupportAgent"))
        {
            return new TicketAssignmentResult(false, "The selected user is not an active support agent.");
        }

        if (ticket.AssignedAgentId == agent.Id)
        {
            return new TicketAssignmentResult(false, "The ticket is already assigned to this agent.");
        }

        var previousAgentId = ticket.AssignedAgentId;
        var oldStatus = ticket.Status;

        ticket.AssignedAgentId = agent.Id;
        ticket.Status = "In Progress";
        if (oldStatus == "Resolved")
        {
            ticket.ResolvedAt = null;
        }
        ticket.UpdatedAt = DateTime.UtcNow;

        _context.TicketStatusHistories.Add(new TicketStatusHistory
        {
            TicketId = ticket.Id,
            OldStatus = oldStatus,
            NewStatus = ticket.Status,
            ChangedById = changedByUserId,
            Note = previousAgentId is null
                ? $"Assigned to {agent.FullName}."
                : $"Reassigned to {agent.FullName}."
        });

        _notifications.Add(agent.Id, ticket.Id,
            $"Ticket {ticket.TicketNumber} was assigned to you.");

        if (ticket.RequesterId != agent.Id)
        {
            var requesterMessage = oldStatus != "In Progress"
                ? $"Your ticket {ticket.TicketNumber} was assigned to {agent.FullName} and is now In Progress."
                : $"Your ticket {ticket.TicketNumber} was assigned to {agent.FullName}.";

            _notifications.Add(ticket.RequesterId, ticket.Id, requesterMessage);
        }

        if (previousAgentId is not null)
        {
            _notifications.Add(previousAgentId, ticket.Id,
                $"Ticket {ticket.TicketNumber} was reassigned to another agent.");
        }

        await _context.SaveChangesAsync();

        return new TicketAssignmentResult(true, $"Ticket {ticket.TicketNumber} was assigned to {agent.FullName}.");
    }
}
