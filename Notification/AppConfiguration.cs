namespace Notification
{
    public static class AppConfiguration
    {
        public static void RegisterConfig(this IServiceCollection services)
        {
            //Reposatory
            services.AddScoped<IReposatory<Notifications>, Reposatory<Notifications>>();
            services.AddScoped<IReposatory<EmailTemplate>, Reposatory<EmailTemplate>>();

            //Unit of work
            services.AddScoped<IUnitOfWork, UnitOfWork>();


            //servic
            services.AddScoped<ICurrentUser, CurrentUser>();
            services.AddScoped<INotificationSender, NotificationSender>();
            services.AddSingleton<IUserIdProvider, UserIdProvider>();
            services.AddHttpContextAccessor();

            //SignalR
            services.AddSignalR();
        }
    }
}
