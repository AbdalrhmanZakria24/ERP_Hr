using Scalar.AspNetCore;

namespace Leave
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
            
            //Register Configuration
            builder.Services.RegisterConfig();

            //Http context
            builder.Services.AddHttpContextAccessor();

            //DBContext
            builder.Services.AddDbContext<LeaveDBContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("LeaveConnection"));
            });

            //Jwt
            builder.Services.AddJwtAuthentication(builder.Configuration);

            //MadiatR
            builder.Services.AddMediatR(cnf =>
            {
                cnf.RegisterServicesFromAssemblies(typeof(CreateLeaveApprovaCommand).Assembly);
                cnf.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            //FluentValidation
            builder.Services.AddValidatorsFromAssembly(typeof(CreateLeaveApprovaCommandValidator).Assembly);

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
