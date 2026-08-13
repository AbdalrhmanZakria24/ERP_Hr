namespace TenantServisce
{
    public static class AppConfiguration
    {
        public static void RigesterConfig(this IServiceCollection service)
        {
            //Reposatory
            service.AddScoped<IReposatory<Tenant>, Reposatory<Tenant>>();
            service.AddScoped<IReposatory<TenantSettings>, Reposatory<TenantSettings>>();

            //UnitOfWork
            service.AddScoped<IUnitOfWork, UnitOfWork>();

            //Events
            service.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
           
        }
    }
}
