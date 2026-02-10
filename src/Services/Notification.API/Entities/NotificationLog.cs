namespace Notification.API.Entities;

public class NotificationLog
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Message { get; set; }
    public DateTime SentDate { get; set; }
}