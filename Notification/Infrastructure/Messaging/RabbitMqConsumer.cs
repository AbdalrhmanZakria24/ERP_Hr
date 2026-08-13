using BuildingBlocks.Messaging.Contracts.Employee.CreateEmployee;
using Microsoft.Extensions.Options;
using Notification.Application.CQRS.Command.NotificationCommand.CreateNotification;
using RabbitMQ.Client;

namespace Notification.Infrastructure.Messaging
{
    public class RabbitMqConsumer : BackgroundService
    {
        private readonly ILogger<RabbitMqConsumer> _logger;
        private readonly IRabbitMqConnection _connection;
        private readonly IMediator _mediator;
        private readonly RabbitMqSettings _settings;

        public RabbitMqConsumer(
            ILogger<RabbitMqConsumer> logger,
            IRabbitMqConnection connection,
            IOptions<RabbitMqSettings> options,
            IMediator mediator)
        {
            _logger = logger;
            _connection = connection;
            _mediator = mediator;
            _settings = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var connection = await _connection.GetConnectionAsync();

            await using var channel = await connection.CreateChannelAsync();

            _logger.LogInformation("RabbitMQ Consumer Started...");

            await channel.QueueDeclareAsync(queue: "notification.employee.created",
                durable: true, exclusive: false, autoDelete: false);

            await channel.QueueBindAsync(
                queue: "notification.employee.created",
                exchange: _settings.ExchangeName,
                routingKey: nameof(EmployeeCreatedIntegrationEvent));

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (_, args) =>
            {
                var body = args.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var @event = JsonSerializer.Deserialize<EmployeeCreatedIntegrationEvent>(json);
                if (@event is null)
                    return;

                await _mediator.Send(
                    new CreateNotificationCommand(
                        receiverId: @event.EmployeeId,
                        title: "Employee Created",
                        message: $"Welcome {@event.FirstName} {@event.LastName}",
                        type: NotificationType.Attendance,
                        channel: NotificationChannel.InApp,
                        referenceId: @event.EmployeeId,
                        tenantId: @event.TenantId),
                    stoppingToken);
            };

            await channel.BasicConsumeAsync(queue: "notification.employee.created",
                autoAck: true,consumer: consumer);

            _logger.LogInformation("Waiting for messages...");


            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
