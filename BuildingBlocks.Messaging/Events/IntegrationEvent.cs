using BuildingBlocks.Messaging.Abstractions;

namespace BuildingBlocks.Messaging.Events
{
    public abstract record IntegrationEvent : IIntegrationEvent
    {
        public Guid EventId { get; init; } = Guid.NewGuid();

        public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
    }
}
