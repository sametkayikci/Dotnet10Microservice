namespace Order.API.EventBusConsumer;

public class StockReservedConsumer(IOrderRepository repository, ILogger<StockReservedConsumer> logger)
    : IConsumer<StockReservedEvent>
{
    private readonly ILogger<StockReservedConsumer> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    private readonly IOrderRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

    public async Task Consume(ConsumeContext<StockReservedEvent> context)
    {
        var order = await _repository.GetOrderById(context.Message.OrderId);
        order.Status = OrderStatusConstants.Confirmed;
        await _repository.UpdateOrder(order);
        _logger.LogInformation("Order {OrderId} confirmed after stock reservation.", order.Id);
    }
}