
using Employee.API.Exceptions;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
namespace Employee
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

            //DBContext
            builder.Services.AddDbContext<EmployeeDBContext>(option =>
            {
                option.UseSqlServer(
                    builder.Configuration.GetConnectionString("EmployeeConnection")
                    );
            });

            //RabbitMQ
            builder.Services.AddMessaging(builder.Configuration);

            //Service
            builder.Services.RgisterConfg();
            builder.Services.AddHttpContextAccessor();


            //JWT
            builder.Services.AddJwtAuthentication(builder.Configuration);

            //MadaitR
            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(CreateEmployeeCommand).Assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            //FluentValidation
            builder.Services.AddValidatorsFromAssembly(typeof(CreateEmployeeCommandValidator).Assembly);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }
            app.UseExceptionHandler();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
