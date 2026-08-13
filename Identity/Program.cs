using BuildingBlocks.Messaging.DependencyInjection;
using ERP_Hr;
using Identity.Infrastructure.Consumer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

namespace Identity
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

            //AppConfiguration
            builder.Services.RegisterConfig(builder.Configuration);

            //IdentityServiceDB
            builder.Services.AddDbContext<IdentityDBcontext>(option =>
            {
                option.UseSqlServer(
                    builder.Configuration.GetConnectionString("IdentityConnection")
                    );
            });

            //MediateR
            builder.Services.AddMediatR(con =>
            {
                con.RegisterServicesFromAssembly(typeof(RegisterCommandHandlar).Assembly);
            });

            //FluentValidator
            builder.Services.AddValidatorsFromAssembly(typeof(RegisterCommandValidator).Assembly);

            //RabbitMQ
            builder.Services.AddMessaging(builder.Configuration);

            //Consumer
            builder.Services.AddHostedService<TenantServicConsumer>();


            //Identity
            builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
            })
                .AddEntityFrameworkStores<IdentityDBcontext>()
                .AddDefaultTokenProviders();

            //Jwt
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                                  Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                    };
                });


            var app = builder.Build();


            using (var scope = app.Services.CreateScope())
            {
                var initializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
                initializer.Initialize();
            }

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
