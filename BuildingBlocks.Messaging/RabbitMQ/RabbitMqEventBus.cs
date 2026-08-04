using BuildingBlocks.Messaging.Abstractions;
using BuildingBlocks.Messaging.RabbitMQ.Interfaces;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace BuildingBlocks.Messaging.RabbitMQ
{
    public class RabbitMqEventBus : IEventBus
    {
        private readonly IRabbitMqConnection _connection;
        private readonly RabbitMqSettings _settings;

        public RabbitMqEventBus(
            IRabbitMqConnection connection,
            IOptions<RabbitMqSettings> options)
        {
            _connection = connection;
            _settings = options.Value;
        }

        public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default)
        where T : IIntegrationEvent
        {
            var connection = await _connection.GetConnectionAsync();

            await using var channel = await connection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(
                exchange: _settings.ExchangeName,
                type: ExchangeType.Topic,
                durable: true);

            var body = Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(@event));

            var routingKey = typeof(T).Name;

            await channel.BasicPublishAsync(
                exchange: _settings.ExchangeName,
                routingKey: routingKey,
                mandatory: false,
                body: body,
                cancellationToken: cancellationToken);
        }
    }
}
