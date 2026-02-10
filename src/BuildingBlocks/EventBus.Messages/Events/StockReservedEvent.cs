namespace EventBus.Messages.Events;

public record StockReservedEvent : IntegrationBaseEvent
{
    public int OrderId { get; init; }
}