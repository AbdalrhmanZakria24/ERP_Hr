using Attendance.Infrastructure.Events;

namespace Attendance
{
    public static class AppConfiguratrion
    {
        public static void RigesterConfig(this IServiceCollection services)
        {
            //Reposatory
            services.AddScoped<IReposatory<Attendances>, Reposatory<Attendances>>();
            services.AddScoped<IReposatory<Domain.Entities.Shift>, Reposatory<Domain.Entities.Shift>>();
            services.AddScoped<IReposatory<ShiftAssignment>, Reposatory<ShiftAssignment>>();
            services.AddScoped<IReposatory<Holiday>, Reposatory<Holiday>>();
            services.AddScoped<IReposatory<Weekend>, Reposatory<Weekend>>();

            //unit of work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            //mapster
            var config = TypeAdapterConfig.GlobalSettings;

            config.Scan(typeof(AttendanceMappingConfig).Assembly);

            services.AddSingleton(config);

            //Services
            services.AddScoped<ICurrentUser, CurrentUser>();
            services.AddHttpContextAccessor();
            services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();


        }
    }
}
