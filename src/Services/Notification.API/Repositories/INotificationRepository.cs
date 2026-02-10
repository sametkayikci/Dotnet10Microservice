namespace Notification.API.Repositories;

public interface INotificationRepository
{
    Task<IEnumerable<NotificationLog>> GetNotificationLogs();
    Task<NotificationLog> CreateNotificationLog(NotificationLog notificationLog);
}

public class NotificationRepository(NotificationContext context) : INotificationRepository
{
    private readonly NotificationContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<IEnumerable<NotificationLog>> GetNotificationLogs()
    {
        return await _context.NotificationLogs.ToListAsync();
    }

    public async Task<NotificationLog> CreateNotificationLog(NotificationLog notificationLog)
    {
        _context.NotificationLogs.Add(notificationLog);
        await _context.SaveChangesAsync();
        return notificationLog;
    }
}