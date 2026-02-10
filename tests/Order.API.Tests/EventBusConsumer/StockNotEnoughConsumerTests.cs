namespace Order.API.Tests.EventBusConsumer;

public class StockNotEnoughConsumerTests
{
    private readonly Mock<ConsumeContext<StockNotEnoughEvent>> _consumeContextMock;
    private readonly StockNotEnoughConsumer _consumer;
    private readonly Mock<IOrderRepository> _repositoryMock;

    public StockNotEnoughConsumerTests()
    {
        _repositoryMock = new Mock<IOrderRepository>();
        var loggerMock = new Mock<ILogger<StockNotEnoughConsumer>>();
        _consumeContextMock = new Mock<ConsumeContext<StockNotEnoughEvent>>();
        _consumer = new StockNotEnoughConsumer(_repositoryMock.Object, loggerMock.Object);
    }

    [Fact]
    public async Task Consume_ShouldUpdateOrderStatusToFailed_WhenOrderExists()
    {
        // Arrange
        const int orderId = 1;
        var order = new Entities.Order
        {
            Id = orderId,
            UserName = "testuser",
            TotalPrice = 100m,
            ProductId = 1,
            Quantity = 2,
            Status = OrderStatusConstants.Pending,
            CreatedDate = DateTime.UtcNow
        };

        var stockNotEnoughEvent = new StockNotEnoughEvent { OrderId = orderId };
        _consumeContextMock.Setup(c => c.Message).Returns(stockNotEnoughEvent);
        _repositoryMock.Setup(r => r.GetOrderById(orderId)).ReturnsAsync(order);

        // Act
        await _consumer.Consume(_consumeContextMock.Object);

        // Assert
        order.Status.Should().Be(OrderStatusConstants.Failed);
        _repositoryMock.Verify(r => r.GetOrderById(orderId), Times.Once);
        _repositoryMock.Verify(r => r.UpdateOrder(It.Is<Entities.Order>(o => o.Status == OrderStatusConstants.Failed)),
            Times.Once);
    }

    [Fact]
    public async Task Consume_ShouldNotUpdateOrder_WhenOrderDoesNotExist()
    {
        // Arrange
        var orderId = 999;
        var stockNotEnoughEvent = new StockNotEnoughEvent { OrderId = orderId };
        _consumeContextMock.Setup(c => c.Message).Returns(stockNotEnoughEvent);
        _repositoryMock.Setup(r => r.GetOrderById(orderId)).ReturnsAsync((Entities.Order?)null);

        // Act
        await _consumer.Consume(_consumeContextMock.Object);

        // Assert
        _repositoryMock.Verify(r => r.GetOrderById(orderId), Times.Once);
        _repositoryMock.Verify(r => r.UpdateOrder(It.IsAny<Entities.Order>()), Times.Never);
    }
}