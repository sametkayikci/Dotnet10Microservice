namespace Notification.API.Tests.EventBusConsumer;

public class OrderCreatedConsumerTests : IDisposable
{
    private readonly Mock<ConsumeContext<OrderCreatedEvent>> _consumeContextMock;
    private readonly OrderCreatedConsumer _consumer;
    private readonly NotificationContext _context;

    public OrderCreatedConsumerTests()
    {
        var options = new DbContextOptionsBuilder<NotificationContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new NotificationContext(options);
        INotificationRepository repository = new NotificationRepository(_context);
        var loggerMock = new Mock<ILogger<OrderCreatedConsumer>>();
        _consumeContextMock = new Mock<ConsumeContext<OrderCreatedEvent>>();
        _consumer = new OrderCreatedConsumer(repository, loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task Consume_ShouldCreateNotificationLog_WhenOrderCreatedEventReceived()
    {
        // Arrange
        var orderCreatedEvent = new OrderCreatedEvent
        {
            OrderId = 1,
            UserName = "testuser",
            TotalPrice = 100.50m,
            ProductId = 1,
            Quantity = 2
        };

        _consumeContextMock.Setup(c => c.Message).Returns(orderCreatedEvent);

        // Act
        await _consumer.Consume(_consumeContextMock.Object);

        // Assert
        var notificationLogs = await _context.NotificationLogs.ToListAsync();
        notificationLogs.Should().HaveCount(1);

        var notification = notificationLogs.First();
        notification.UserName.Should().Be("testuser");
        notification.Message.Should().Contain("Order created successfully");
        notification.Message.Should().Contain("100");
        notification.Message.Should().Contain("50");
        notification.SentDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Consume_ShouldCreateMultipleNotificationLogs_WhenMultipleEventsReceived()
    {
        // Arrange
        var event1 = new OrderCreatedEvent
        {
            OrderId = 1,
            UserName = "user1",
            TotalPrice = 100m,
            ProductId = 1,
            Quantity = 2
        };

        var event2 = new OrderCreatedEvent
        {
            OrderId = 2,
            UserName = "user2",
            TotalPrice = 200m,
            ProductId = 2,
            Quantity = 3
        };

        _consumeContextMock.Setup(c => c.Message).Returns(event1);
        await _consumer.Consume(_consumeContextMock.Object);

        _consumeContextMock.Setup(c => c.Message).Returns(event2);
        await _consumer.Consume(_consumeContextMock.Object);

        // Assert
        var notificationLogs = await _context.NotificationLogs.ToListAsync();
        notificationLogs.Should().HaveCount(2);
        notificationLogs.Should().Contain(n => n.UserName == "user1");
        notificationLogs.Should().Contain(n => n.UserName == "user2");
    }

    [Fact]
    public async Task Consume_ShouldFormatMessageCorrectly_WithTotalPrice()
    {
        // Arrange
        var orderCreatedEvent = new OrderCreatedEvent
        {
            OrderId = 1,
            UserName = "testuser",
            TotalPrice = 1234.56m,
            ProductId = 1,
            Quantity = 2
        };

        _consumeContextMock.Setup(c => c.Message).Returns(orderCreatedEvent);

        // Act
        await _consumer.Consume(_consumeContextMock.Object);

        // Assert
        var notification = await _context.NotificationLogs.FirstAsync();
        notification.Message.Should().Contain("Order created successfully. Total Price:");
        notification.Message.Should().Contain("1234");
        notification.Message.Should().Contain("56");
    }
}