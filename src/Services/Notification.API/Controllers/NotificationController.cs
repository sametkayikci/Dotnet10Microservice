namespace Notification.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[EnableRateLimiting("fixed")]
public class NotificationController(INotificationRepository repository) : ControllerBase
{
    private readonly INotificationRepository _repository =
        repository ?? throw new ArgumentNullException(nameof(repository));

    [HttpGet("notifications")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<NotificationDto>))]
    public async Task<IActionResult> Notifications()
    {
        var logs = await _repository.GetNotificationLogs();
        var dtos = logs.Select(l => new NotificationDto(l.Id, l.UserName, l.Message, l.SentDate));
        return Ok(dtos);
    }
}