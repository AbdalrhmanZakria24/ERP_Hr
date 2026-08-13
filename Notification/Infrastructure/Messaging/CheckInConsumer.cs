using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Notification.Infrastructure.Messaging
{
    public class CheckInConsumer :BackgroundService
    {
        private readonly ILogger<RabbitMqConsumer> _logger;
        private readonly IRabbitMqConnection _connection;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly RabbitMqSettings _settings;

        public CheckInConsumer(
            ILogger<RabbitMqConsumer> logger,
            IRabbitMqConnection connection,
            IOptions<RabbitMqSettings> options,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _connection = connection;
            _scopeFactory = scopeFactory;
            _settings = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var connection = await _connection.GetConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            _logger.LogInformation("Check in Consumer Started...");

            await channel.QueueDeclareAsync(queue: "notification.attendance.checkin",
                durable: true, exclusive: false, autoDelete: false);

            await channel.QueueBindAsync(queue: "notification.attendance.checkin",
                exchange: _settings.ExchangeName,
                routingKey: nameof(CheckInIntegrationEvent));

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (_, args) => // _ => sender  args=> data that RabbitMQ send him
            {
                try
                {
                    var body = args.Body.ToArray();

                    var json = Encoding.UTF8.GetString(body);

                    var @event =
                        JsonSerializer.Deserialize<CheckInIntegrationEvent>(json);

                    if (@event is null)
                    {
                        await channel.BasicNackAsync(
                            args.DeliveryTag,
                            multiple: false,
                            requeue: false);

                        return;
                    }

                    using var scope = _scopeFactory.CreateScope();

                    var mediator = scope.ServiceProvider
                        .GetRequiredService<IMediator>();

                    await mediator.Send(
                        new CreateNotificationCommand(
                            receiverId: @event.employeeId,
                            title: "Check in successfully",
                            message: $"Check in at {@event.checkIn} - " +
                                      $"Shift Id: {@event.shiftId}",
                            type: NotificationType.Attendance,
                            channel: NotificationChannel.InApp,
                            referenceId: @event.EventId,
                            tenantId: @event.tenantId),
                        stoppingToken);

                    await channel.BasicAckAsync(
                        args.DeliveryTag,
                        multiple: false);

                    _logger.LogInformation(
                        "Check In notification created for Employee {EmployeeId}",
                        @event.employeeId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error processing Check In message");

                    await channel.BasicNackAsync(
                        args.DeliveryTag,
                        multiple: false,
                        requeue: false);
                }
            };

            //connect consumer to queue
            await channel.BasicConsumeAsync(queue: "notification.attendance.checkin",
                autoAck: false,consumer: consumer);

            _logger.LogInformation("Waiting for messages...");


            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
