namespace Attendance
{
    public static class AppConfiguratrion
    {
        public static void RigesterConfig(this IServiceCollection services)
        {
            //Reposatory
            services.AddScoped<IReposatory<Attendances>, Reposatory<Attendances>>();
            services.AddScoped<IReposatory<Shift>, Reposatory<Shift>>();
            services.AddScoped<IReposatory<ShiftAssignment>, Reposatory<ShiftAssignment>>();
            services.AddScoped<IReposatory<Holiday>, Reposatory<Holiday>>();
            services.AddScoped<IReposatory<Weekend>, Reposatory<Weekend>>();

            //unit of work
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }
    }
}
