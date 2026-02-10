namespace Order.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[EnableRateLimiting("fixed")]
public class OrderController(
    IOrderRepository repository,
    OrderContext context,
    IPublishEndpoint publishEndpoint,
    ILogger<OrderController> logger)
    : ControllerBase
{
    private readonly OrderContext _context = context ?? throw new ArgumentNullException(nameof(context));
    private readonly ILogger<OrderController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    private readonly IPublishEndpoint _publishEndpoint =
        publishEndpoint ?? throw new ArgumentNullException(nameof(publishEndpoint));

    private readonly IOrderRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

    [HttpGet("orders")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<OrderDto>))]
    public async Task<IActionResult> Orders()
    {
        var orders = await _repository.GetOrders();
        var orderDtos = orders.Select(o =>
            new OrderDto(o.Id, o.UserName, o.TotalPrice, o.ProductId, o.Quantity, o.Status, o.CreatedDate));
        return Ok(orderDtos);
    }

    [HttpPost("checkout")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderDto))]
    public async Task<IActionResult> Checkout([FromBody] CheckoutOrderDto checkoutOrderDto)
    {
        var order = new Entities.Order
        {
            UserName = checkoutOrderDto.UserName,
            TotalPrice = checkoutOrderDto.TotalPrice,
            ProductId = checkoutOrderDto.ProductId,
            Quantity = checkoutOrderDto.Quantity,
            CreatedDate = DateTime.UtcNow,
            Status = OrderStatusConstants.Pending
        };

        await _repository.CreateOrder(order);

        var eventMessage = new OrderCreatedEvent
        {
            OrderId = order.Id,
            UserName = order.UserName,
            TotalPrice = order.TotalPrice,
            ProductId = order.ProductId,
            Quantity = order.Quantity
        };

        await _publishEndpoint.Publish(eventMessage);

        await _context.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} created and published to event bus.", order.Id);

        var orderDto = new OrderDto(order.Id, order.UserName, order.TotalPrice, order.ProductId, order.Quantity,
            order.Status, order.CreatedDate);
        return Ok(orderDto);
    }
}