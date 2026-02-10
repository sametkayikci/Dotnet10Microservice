namespace EventBus.Messages.Events;

public record StockNotEnoughEvent : IntegrationBaseEvent
{
    public int OrderId { get; init; }
}