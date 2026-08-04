
using Notification.API.Hubs;
using Notification.Infrastructure.Messaging;
using Notification.Infrastructure.NotificationDB;
using Scalar.AspNetCore;

namespace Notification
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            //DB context
            builder.Services.AddDbContext<NotificationDBContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("NotificationConnection"));
            });

            //RabbitMQ
            builder.Services.AddMessaging(builder.Configuration);
            builder.Services.AddHostedService<RabbitMqConsumer>();

            //JWT
            builder.Services.AddJwtAuthentication(builder.Configuration);

            //Configuration
            builder.Services.RegisterConfig();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();
            app.MapHub<NotificationHub>("/notificationHub");

            app.Run();
        }
    }
}
