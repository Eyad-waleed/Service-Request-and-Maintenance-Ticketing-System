using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Service_Request_and_Maintenance_Ticketing_System.Model;
using Service_Request_and_Maintenance_Ticketing_System.Services;

namespace Service_Request_and_Maintenance_Ticketing_System.ViewComponents;

// The data shown by the bell in the top bar
public class NotificationBellModel
{
    public int UnreadCount { get; set; }
    public List<Notification> Latest { get; set; } = new();
}

public class NotificationBellViewComponent : ViewComponent
{
    private readonly INotificationService _notifications;
    private readonly UserManager<ApplicationUser> _userManager;

    public NotificationBellViewComponent(
        INotificationService notifications,
        UserManager<ApplicationUser> userManager)
    {
        _notifications = notifications;
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = _userManager.GetUserId(UserClaimsPrincipal);
        if (userId is null)
            return Content(string.Empty);

        var model = new NotificationBellModel
        {
            UnreadCount = await _notifications.GetUnreadCountAsync(userId),
            Latest = await _notifications.GetLatestAsync(userId, 5)
        };

        return View(model);
    }
}
