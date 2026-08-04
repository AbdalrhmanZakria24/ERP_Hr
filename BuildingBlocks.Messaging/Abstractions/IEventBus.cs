using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Messaging.Abstractions
{
    public interface IEventBus
    {
        Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default)
        where T : IIntegrationEvent;
    }
}
