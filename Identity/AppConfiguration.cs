namespace Identity
{
    public static class AppConfiguration
    {
        public static void RegisterConfig(this IServiceCollection services, IConfiguration configuration)
        {
            //Email sender
            services.AddScoped<ISendEmail, SendEmail>();

            //Db Initialize()
            services.AddScoped<IDbInitializer, DbInitializer>();

            //Service
            services.AddTransient<IJwtTokenService , JwtTokenService>();
            services.AddTransient<IRefreshTokenGenerator , RefreshTokenGenerator>();

            //Unit of work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            //Reposatoty
            services.AddScoped<IReposatory<RefreshToken>  , Reposatory<RefreshToken>>();
            services.AddScoped<IReposatory<ApplicationUserOtp>  , Reposatory<ApplicationUserOtp>>();
            services.AddScoped<IReposatory<TenantReference>  , Reposatory<TenantReference>>();

            //Claint option
            services.Configure<ClientAppOptions>(
                     configuration.GetSection(ClientAppOptions.SectionName));
        }
    }
}
