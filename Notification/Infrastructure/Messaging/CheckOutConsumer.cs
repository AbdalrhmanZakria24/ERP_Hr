using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Notification.Infrastructure.Messaging
{
    public class CheckOutConsumer : BackgroundService
    {
        private readonly ILogger<CheckOutConsumer> _logger;
        private readonly RabbitMqSettings _settings;
        private readonly IRabbitMqConnection _connection;
        private readonly IServiceScopeFactory _scopeFactory;

        public CheckOutConsumer(ILogger<CheckOutConsumer> logger,
            IOptions<RabbitMqSettings> options,
            IRabbitMqConnection connection,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _settings = options.Value;
            _connection = connection;
            _scopeFactory = scopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var connection = await _connection.GetConnectionAsync();
            await using var channal = await connection.CreateChannelAsync();

            _logger.LogInformation("check out consumer start...");

            await channal.QueueDeclareAsync(queue: "notification.attendance.checkOut",
                durable: true, exclusive: false, autoDelete: false);

            await channal.QueueBindAsync(queue: "notification.attendance.checkOut",
                exchange: _settings.ExchangeName,
                routingKey: nameof(CheckoutIntegrationEvent));

            var consumer = new AsyncEventingBasicConsumer(channal);

            consumer.ReceivedAsync += async (_, arg) =>
            {
                try
                {
                    var body = arg.Body.ToArray();
                    var json = Encoding.UTF8.GetString(body);
                    var @event = JsonSerializer.Deserialize<CheckoutIntegrationEvent>(json);

                    if (@event is null)
                    {
                        await channal.BasicNackAsync(
                           arg.DeliveryTag,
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
                            title: "check out successfully",
                            message: $"thank you {@event.employeeId} - " +
                                     $"shift Id: {@event.shiftId} " +
                                     $"Check out: {@event.checkOut} " +
                                     $"worked minutes: {@event.WorkedMinutes} " +
                                     $"Late minutes: {@event.LateMinutes} " +
                                     $"Early leave minutes: {@event.EarlyLeaveMinutes} " +
                                     $"overtime minutes: {@event.OvertimeMinutes}",
                            type: NotificationType.Attendance,
                            channel: NotificationChannel.InApp,
                            referenceId: @event.EventId,
                            tenantId: @event.tenantId),
                        stoppingToken);

                    await channal.BasicAckAsync(
                     arg.DeliveryTag,
                     multiple: false);

                    _logger.LogInformation(
                       "Check Out notification created for Employee {EmployeeId}",
                       @event.employeeId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                      ex,
                      "Error processing Check Out message");

                    await channal.BasicNackAsync(
                        arg.DeliveryTag,
                        multiple: false,
                        requeue: false);
                }

            };

            await channal.BasicConsumeAsync(queue: "notification.attendance.checkOut",
                autoAck: false, consumer: consumer);

            _logger.LogInformation("Waiting for messages...");

            await Task.Delay(Timeout.Infinite, stoppingToken);


        }
    }
}
