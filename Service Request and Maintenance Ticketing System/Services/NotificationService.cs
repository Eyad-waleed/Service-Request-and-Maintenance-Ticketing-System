using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Services;

public interface INotificationService
{
    // Adds a notification to the DbContext. It does NOT save.
    // The caller must call SaveChangesAsync(), so the notification is saved
    // together with the change that caused it.
    void Add(string userId, int? ticketId, string message);

    Task<int> GetUnreadCountAsync(string userId);
    Task<List<Notification>> GetLatestAsync(string userId, int count);

    // Marks one notification as read (only if it belongs to this user) and returns it.
    Task<Notification?> MarkAsReadAsync(int notificationId, string userId);

    Task MarkAllAsReadAsync(string userId);
}

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _context;

    public NotificationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(string userId, int? ticketId, string message)
    {
        _context.Notifications.Add(new Notification
        {
            UserId = userId,
            TicketId = ticketId,
            Message = message,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
    }

    public async Task<int> GetUnreadCountAsync(string userId)
    {
        return await _context.Notifications
            .CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task<List<Notification>> GetLatestAsync(string userId, int count)
    {
        return await _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<Notification?> MarkAsReadAsync(int notificationId, string userId)
    {
        // Filtering by UserId means nobody can touch another user's notification.
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notification is null)
            return null;

        notification.IsRead = true;
        await _context.SaveChangesAsync();
        return notification;
    }

    public async Task MarkAllAsReadAsync(string userId)
    {
        var unread = await _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync();

        foreach (var notification in unread)
            notification.IsRead = true;

        await _context.SaveChangesAsync();
    }
}
