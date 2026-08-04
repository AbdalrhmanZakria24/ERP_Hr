using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Messaging.Abstractions
{
    public interface IEventSubscription
    {
        string QueueName { get; }

        string RoutingKey { get; }

        Type EventType { get; }

        Type HandlerType { get; }
    }
}
