using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Request_and_Maintenance_Ticketing_System.Model;
using Service_Request_and_Maintenance_Ticketing_System.Services;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Notifications;

[Authorize]
public class IndexModel : PageModel
{
    private readonly INotificationService _notifications;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(
        INotificationService notifications,
        UserManager<ApplicationUser> userManager)
    {
        _notifications = notifications;
        _userManager = userManager;
    }

    public List<Notification> Items { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User)!;
        Items = await _notifications.GetLatestAsync(userId, 50);
    }

    // Called when a notification is clicked: mark it as read, then open its ticket.
    public async Task<IActionResult> OnGetOpenAsync(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var notification = await _notifications.MarkAsReadAsync(id, userId);

        if (notification?.TicketId is int ticketId)
            return RedirectToPage("/Tickets/Details", new { id = ticketId });

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostMarkAllReadAsync()
    {
        var userId = _userManager.GetUserId(User)!;
        await _notifications.MarkAllAsReadAsync(userId);
        return RedirectToPage();
    }
}
