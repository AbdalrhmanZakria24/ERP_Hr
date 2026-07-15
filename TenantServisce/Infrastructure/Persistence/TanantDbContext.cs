using Microsoft.EntityFrameworkCore;
namespace TenantServisce.Infrastructure.Persistence
{
    public class TanantDbContext :DbContext
    {
        public TanantDbContext(DbContextOptions<TanantDbContext> options) : base(options)
        {        
        }

        public DbSet<Tenant> tenants { get; set; }
        public DbSet<TenantSettings> tenantSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TanantDbContext).Assembly);
        }
    }
}
