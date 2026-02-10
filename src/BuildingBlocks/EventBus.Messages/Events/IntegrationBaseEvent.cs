namespace EventBus.Messages.Events;

public record IntegrationBaseEvent(Guid Id, DateTime CreationDate)
{
    protected IntegrationBaseEvent() : this(Guid.NewGuid(), DateTime.UtcNow)
    {
    }
}