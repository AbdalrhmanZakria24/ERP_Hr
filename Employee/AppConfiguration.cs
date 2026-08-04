using Employee.Infrastructure.Events;

namespace Employee
{
    public static class AppConfiguration
    {
        public static void RgisterConfg(this IServiceCollection services)
        {
            //Reposatory
            services.AddScoped<IReposatory<Domain.Entities.Employee>, Reposatory<Domain.Entities.Employee>>();
            services.AddScoped<IReposatory<Department>  , Reposatory<Department>>();
            services.AddScoped<IReposatory<Position>  , Reposatory<Position>>();
            services.AddScoped<IReposatory<Branch>  , Reposatory<Branch>>();

            //service
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
            

            //UnitOfWork
            services.AddScoped<IUnitOfWork,UnitOfWork>();

        }
    }
}
