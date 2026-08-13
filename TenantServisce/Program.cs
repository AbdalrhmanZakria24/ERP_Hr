using BuildingBlocks.Messaging.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Scalar;
using Scalar.AspNetCore;
using TenantServisce.Application.Behaviors;
using TenantServisce.Application.IntegrationEvents;

namespace TenantServisce
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            //AppCOnfig
            builder.Services.RigesterConfig();

            //MadiatR
            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(CreateTenantCommandHandler).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(TenantDomainEventHandler).Assembly);
            });

            //RabbitMQ
            builder.Services.AddMessaging(builder.Configuration);

            //fluent Validator
            builder.Services.AddValidatorsFromAssembly(typeof(CreateTenantCommandValidator).Assembly);

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Pipeline Behavior

            builder.Services.AddTransient(
                typeof(IPipelineBehavior<,>),
                typeof(ValidationBehavior<,>)
                );
                
            //Sql
            builder.Services.AddDbContext<TanantDbContext>(option =>
            {
                option.UseSqlServer(
                    builder.Configuration.GetConnectionString("TenantConnection")
                    );
            });

            //Exception
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

            builder.Services.AddProblemDetails();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseExceptionHandler();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
