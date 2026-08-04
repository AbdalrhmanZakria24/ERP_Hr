using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlocks.Messaging.RabbitMQ.Interfaces
{
    public interface IRabbitMqConnection : IAsyncDisposable
    {

        public Task<IConnection> GetConnectionAsync();
    }
}
