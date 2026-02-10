namespace Notification.API.EventBusConsumer;

public class OrderCreatedConsumer(INotificationRepository repository, ILogger<OrderCreatedConsumer> logger)
    : IConsumer<OrderCreatedEvent>
{
    private readonly ILogger<OrderCreatedConsumer> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    private readonly INotificationRepository _repository =
        repository ?? throw new ArgumentNullException(nameof(repository));

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var log = new NotificationLog
        {
            UserName = context.Message.UserName,
            Message = $"Order created successfully. Total Price: {context.Message.TotalPrice}",
            SentDate = DateTime.UtcNow
        };

        //todo send sms
        //todo send email

        await _repository.CreateNotificationLog(log);

        _logger.LogInformation("Notification sent to user {MessageUserName} for order.", context.Message.UserName);
    }
}