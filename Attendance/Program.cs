using Scalar.AspNetCore;
using BuildingBlocks.Messaging.DependencyInjection;
namespace Attendance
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

            //Config
            builder.Services.RigesterConfig();

            //JWT
            builder.Services.AddJwtAuthentication(builder.Configuration);

            //DBContext
            builder.Services.AddDbContext<AttendanceDBContext>(option =>
            {
                option.UseSqlServer(
                    builder.Configuration.GetConnectionString("AttendanceConnection")
                    );
            });

            //RabbitMQ
            builder.Services.AddMessaging(builder.Configuration);

            //MediateR
            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(typeof(UpdateAttendanceCommand).Assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            //Fluent validation
            builder.Services.AddValidatorsFromAssembly(typeof(UpdateAttendanceCommandValidator).Assembly);

            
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

            app.Run();
        }
    }
}
