namespace Order.API.Tests.Controllers;

public class OrderControllerTests
{
    private readonly OrderContext _context;
    private readonly OrderController _controller;
    private readonly Mock<ILogger<OrderController>> _loggerMock;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;
    private readonly Mock<IOrderRepository> _repositoryMock;

    public OrderControllerTests()
    {
        _repositoryMock = new Mock<IOrderRepository>();
        _publishEndpointMock = new Mock<IPublishEndpoint>();
        _loggerMock = new Mock<ILogger<OrderController>>();

        var options = new DbContextOptionsBuilder<OrderContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new OrderContext(options);

        _controller = new OrderController(
            _repositoryMock.Object,
            _context,
            _publishEndpointMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Orders_ShouldReturnOkWithOrderDtos_WhenOrdersExist()
    {
        // Arrange
        var orders = new List<Entities.Order>
        {
            new()
            {
                Id = 1,
                UserName = "testuser",
                TotalPrice = 100.50m,
                ProductId = 1,
                Quantity = 2,
                Status = OrderStatusConstants.Pending,
                CreatedDate = DateTime.UtcNow
            },
            new()
            {
                Id = 2,
                UserName = "testuser2",
                TotalPrice = 200.75m,
                ProductId = 2,
                Quantity = 3,
                Status = OrderStatusConstants.Confirmed,
                CreatedDate = DateTime.UtcNow
            }
        };

        _repositoryMock.Setup(r => r.GetOrders()).ReturnsAsync(orders);

        // Act
        var result = await _controller.Orders();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

        var orderDtos = okResult.Value as IEnumerable<OrderDto>;
        var enumerable = orderDtos!.ToList();
        enumerable.Should().NotBeNull();
        enumerable!.Should().HaveCount(2);
        enumerable.First().Id.Should().Be(1);
        enumerable.First().UserName.Should().Be("testuser");
    }

    [Fact]
    public async Task Orders_ShouldReturnOkWithEmptyList_WhenNoOrdersExist()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetOrders()).ReturnsAsync(new List<Entities.Order>());

        // Act
        var result = await _controller.Orders();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

        var orderDtos = okResult.Value as IEnumerable<OrderDto>;
        var enumerable = orderDtos!.ToList();
        enumerable.Should().NotBeNull();
        enumerable!.Should().BeEmpty();
    }

    [Fact]
    public async Task Checkout_ShouldCreateOrderAndPublishEvent_WhenValidDto()
    {
        // Arrange
        var checkoutDto = new CheckoutOrderDto(
            "testuser",
            100.50m,
            1,
            2);

        Entities.Order? capturedOrder = null;
        _repositoryMock.Setup(r => r.CreateOrder(It.IsAny<Entities.Order>()))
            .Returns<Entities.Order>(async order =>
            {
                capturedOrder = order;
                order.Id = 1;
                return await Task.FromResult(order);
            });

        // Act
        var result = await _controller.Checkout(checkoutDto);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

        _repositoryMock.Verify(r => r.CreateOrder(It.Is<Entities.Order>(o =>
            o.UserName == checkoutDto.UserName &&
            o.TotalPrice == checkoutDto.TotalPrice &&
            o.ProductId == checkoutDto.ProductId &&
            o.Quantity == checkoutDto.Quantity &&
            o.Status == OrderStatusConstants.Pending
        )), Times.Once);

        _publishEndpointMock.Verify(p => p.Publish(
            It.Is<OrderCreatedEvent>(e =>
                e.OrderId == 1 &&
                e.UserName == checkoutDto.UserName &&
                e.TotalPrice == checkoutDto.TotalPrice &&
                e.ProductId == checkoutDto.ProductId &&
                e.Quantity == checkoutDto.Quantity
            ),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact]
    public Task Checkout_ShouldThrowArgumentNullException_WhenRepositoryIsNull()
    {
        // Arrange & Act
        var act = () => new OrderController(
            null!,
            _context,
            _publishEndpointMock.Object,
            _loggerMock.Object);

        // Assert
        act.Should().Throw<ArgumentNullException>();
        return Task.CompletedTask;
    }
}