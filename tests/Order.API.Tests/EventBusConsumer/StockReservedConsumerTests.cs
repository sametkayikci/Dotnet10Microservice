namespace Order.API.Tests.EventBusConsumer;

public class StockReservedConsumerTests
{
    private readonly Mock<ConsumeContext<StockReservedEvent>> _consumeContextMock;
    private readonly StockReservedConsumer _consumer;
    private readonly Mock<ILogger<StockReservedConsumer>> _loggerMock;
    private readonly Mock<IOrderRepository> _repositoryMock;

    public StockReservedConsumerTests()
    {
        _repositoryMock = new Mock<IOrderRepository>();
        _loggerMock = new Mock<ILogger<StockReservedConsumer>>();
        _consumeContextMock = new Mock<ConsumeContext<StockReservedEvent>>();
        _consumer = new StockReservedConsumer(_repositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Consume_ShouldUpdateOrderStatusToConfirmed_WhenOrderExists()
    {
        // Arrange
        var orderId = 1;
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

        var stockReservedEvent = new StockReservedEvent { OrderId = orderId };
        _consumeContextMock.Setup(c => c.Message).Returns(stockReservedEvent);
        _repositoryMock.Setup(r => r.GetOrderById(orderId)).ReturnsAsync(order);

        // Act
        await _consumer.Consume(_consumeContextMock.Object);

        // Assert
        order.Status.Should().Be(OrderStatusConstants.Confirmed);
        _repositoryMock.Verify(r => r.GetOrderById(orderId), Times.Once);
        _repositoryMock.Verify(
            r => r.UpdateOrder(It.Is<Entities.Order>(o => o.Status == OrderStatusConstants.Confirmed)), Times.Once);
    }

    [Fact]
    public async Task Consume_ShouldNotUpdateOrder_WhenOrderDoesNotExist()
    {
        // Arrange
        var orderId = 999;
        var stockReservedEvent = new StockReservedEvent { OrderId = orderId };
        _consumeContextMock.Setup(c => c.Message).Returns(stockReservedEvent);
        _repositoryMock.Setup(r => r.GetOrderById(orderId)).ReturnsAsync((Entities.Order?)null);

        // Act
        await _consumer.Consume(_consumeContextMock.Object);

        // Assert
        _repositoryMock.Verify(r => r.GetOrderById(orderId), Times.Once);
        _repositoryMock.Verify(r => r.UpdateOrder(It.IsAny<Entities.Order>()), Times.Never);
    }
}