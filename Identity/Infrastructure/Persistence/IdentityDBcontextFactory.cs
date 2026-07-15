using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Identity.Infrastructure.Persistence
{
    public class IdentityDBcontextFactory : IDesignTimeDbContextFactory<IdentityDBcontext>
    {
        public IdentityDBcontext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<IdentityDBcontext>();

            options.UseSqlServer(
                "Server=.;Initial Catalog=ERP.IdentityService;Trusted_Connection=True;TrustServerCertificate=True;");

            return new IdentityDBcontext(options.Options);
        }
    }
}
