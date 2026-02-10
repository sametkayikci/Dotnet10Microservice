namespace Order.API.EventBusConsumer;

public class StockNotEnoughConsumer(IOrderRepository repository, ILogger<StockNotEnoughConsumer> logger)
    : IConsumer<StockNotEnoughEvent>
{
    private readonly ILogger<StockNotEnoughConsumer>
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    private readonly IOrderRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

    public async Task Consume(ConsumeContext<StockNotEnoughEvent> context)
    {
        var order = await _repository.GetOrderById(context.Message.OrderId);
        order.Status = OrderStatusConstants.Failed;
        await _repository.UpdateOrder(order);
        _logger.LogWarning("Order {OrderId} failed due to insufficient stock.", order.Id);
    }
}