using BuildingBlocks.Messaging.Contracts.Employee.Tenant;
using BuildingBlocks.Messaging.RabbitMQ;
using BuildingBlocks.Messaging.RabbitMQ.Interfaces;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;

namespace Identity.Infrastructure.Consumer
{
    public class TenantServicConsumer : BackgroundService
    {
        private readonly ILogger<TenantServicConsumer> _logger;
        private readonly IRabbitMqConnection _connection;
        private readonly IServiceScopeFactory _serviceScope;
        private readonly RabbitMqSettings _setting;

        public TenantServicConsumer(ILogger<TenantServicConsumer> logger,
            IRabbitMqConnection connection,
            IOptions<RabbitMqSettings> options,
            IServiceScopeFactory serviceScope)
        {
            _logger = logger;
            _connection = connection;
            _serviceScope = serviceScope;
            _setting = options.Value;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            const string queueName = "Identity.Register.tenantRefrance";
            var connection = await _connection.GetConnectionAsync();

            await using var channal = await connection.CreateChannelAsync();

            _logger.LogInformation("Identity Consumer Started...");

            await channal.QueueDeclareAsync(queue: queueName,
                durable: true, exclusive: false, autoDelete: false);

            await channal.QueueBindAsync(queue: queueName,
                exchange: _setting.ExchangeName,
                routingKey: nameof(TenantCreatedIntegrationEvent));

            var consumer = new AsyncEventingBasicConsumer(channal);

            consumer.ReceivedAsync += async (_, orgs) =>
            {
                try
                {
                    var body = orgs.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);
                    var tenantEvent = JsonSerializer
                    .Deserialize<TenantCreatedIntegrationEvent>(json);
                    if (tenantEvent is null)
                    {
                        await channal.BasicNackAsync(
                            orgs.DeliveryTag,
                            multiple: false,
                            requeue: false);

                        return;
                    }

                    using var scop = _serviceScope.CreateScope();

                    var unitOfWork = scop.ServiceProvider
                    .GetRequiredService<IUnitOfWork>();

                    var existingTenant =await unitOfWork.TenantReferenceReposatory
                    .GetOneAsync(x => x.PublicTenantId == tenantEvent.tenatnId);

                    if (existingTenant is not null)
                    {
                        await channal.BasicAckAsync(
                            orgs.DeliveryTag,
                            multiple: false);

                        _logger.LogInformation(
                            "Tenant Reference already exists. TenantId: {TenantId}",
                            tenantEvent.tenatnId);

                        return;
                    }

                    await unitOfWork.TenantReferenceReposatory
                    .CreateAsync(new TenantReference
                    (tenantEvent.tenatnId,
                    tenantEvent.code,
                    tenantEvent.name)
                    , stoppingToken);

                    await unitOfWork.CommaitAsync();

                    await channal.BasicAckAsync(
                                       orgs.DeliveryTag,
                                       multiple: false);

                    _logger.LogInformation(
                        "Tenant Reference created successfully. TenantId: {TenantId}, Code: {Code}",
                        tenantEvent.tenatnId,
                        tenantEvent.code);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                       ex,
                       "Error processing TenantCreatedIntegrationEvent");

                    await channal.BasicNackAsync(
                        orgs.DeliveryTag,
                        multiple: false,
                        requeue: false);
                }

            };

            await channal.BasicConsumeAsync(queue: queueName,
           autoAck: false, consumer: consumer);

            _logger.LogInformation("Identity Tenant Consumer is waiting for messages...");


            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
