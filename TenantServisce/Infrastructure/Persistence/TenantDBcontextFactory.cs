using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TenantServisce.Infrastructure.Persistence
{
    public class TenantDBcontextFactory : IDesignTimeDbContextFactory<TanantDbContext>
    {
        public TanantDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<TanantDbContext>();

            options.UseSqlServer(
                "Server=.;Initial Catalog=ERP.TenantService;Trusted_Connection=True;TrustServerCertificate=True;"
                );
            return new TanantDbContext(options.Options);
        }
    }
}
