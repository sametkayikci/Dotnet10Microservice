namespace Notification.API.DTOs;

public record NotificationDto(int Id, string UserName, string Message, DateTime SentDate);