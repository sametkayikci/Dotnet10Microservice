namespace EventBus.Messages.Events;

public record OrderCreatedEvent : IntegrationBaseEvent
{
    public int OrderId { get; init; }
    public string UserName { get; init; }
    public decimal TotalPrice { get; init; }
    public int ProductId { get; init; }
    public int Quantity { get; init; }
}