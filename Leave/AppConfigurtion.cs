namespace Leave
{
    public static class AppConfigurtion
    {
        public static void RegisterConfig(this IServiceCollection services)
        {
            //Reposatory
            services.AddScoped<IReposatory<LeaveType>, Reposatory<LeaveType>>();
            services.AddScoped<IReposatory<LeaveRequest>, Reposatory<LeaveRequest>>();
            services.AddScoped<IReposatory<LeaveBalance>, Reposatory<LeaveBalance>>();
            services.AddScoped<IReposatory<LeaveApprovalHistory>, Reposatory<LeaveApprovalHistory>>();

            //Unit of work
            services.AddScoped<IUnitOfWork,UnitOfWork>();

            //mapping
            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(typeof(LeaveRequestConfig).Assembly);

            services.AddSingleton(config);

            //Exception
            services.AddExceptionHandler<GlobelExceptionHandleing>();
            services.AddProblemDetails();

            //service
            services.AddScoped<ICurrentUser,CurrentUser>();
        }
    }
}
