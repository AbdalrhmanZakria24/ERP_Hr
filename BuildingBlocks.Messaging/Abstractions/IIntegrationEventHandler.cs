using BuildingBlocks.Messaging.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Messaging.Abstractions
{
    public interface IIntegrationEventHandler<in TEvent> where TEvent : IntegrationEvent
    {
        Task Handle(TEvent @event, CancellationToken cancellationToken = default);
    }
}
