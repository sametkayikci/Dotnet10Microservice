namespace Stock.API.EventBusConsumer;

public class OrderCreatedConsumer(
    StockContext dbContext,
    IStockRepository repository,
    IPublishEndpoint publishEndpoint,
    ILogger<OrderCreatedConsumer> logger)
    : IConsumer<OrderCreatedEvent>
{
    private readonly StockContext _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    private readonly ILogger<OrderCreatedConsumer> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    private readonly IPublishEndpoint _publishEndpoint =
        publishEndpoint ?? throw new ArgumentNullException(nameof(publishEndpoint));

    private readonly IStockRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        _logger.LogInformation("OrderCreatedEvent consumed for OrderId: {MessageOrderId}", context.Message.OrderId);

        var stock = await _repository.GetStockByProductId(context.Message.ProductId);

        if (stock != null && stock.Count >= context.Message.Quantity)
        {
            stock.Count -= context.Message.Quantity;
            await _repository.UpdateStock(stock);

            await _publishEndpoint.Publish(new StockReservedEvent { OrderId = context.Message.OrderId });

            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Stock reserved for ProductId: {MessageProductId}. Remaining: {StockCount}",
                context.Message.ProductId, stock.Count);
        }
        else
        {
            _logger.LogWarning("Insufficient stock for ProductId: {MessageProductId}", context.Message.ProductId);

            await _publishEndpoint.Publish(new StockNotEnoughEvent { OrderId = context.Message.OrderId });

            await _dbContext.SaveChangesAsync();
        }
    }
}