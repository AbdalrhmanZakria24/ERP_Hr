    using Identity.Domain.Entities;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;

    namespace Identity.Infrastructure.Persistence
    {
        public class IdentityDBcontext : IdentityDbContext<ApplicationUser,ApplicationRole,string>
        {
            public IdentityDBcontext(DbContextOptions<IdentityDBcontext> options):base(options)
            {
            }
            public DbSet<RefreshToken> refreshTokens { get; set; }
            public DbSet<ApplicationUserOtp> ApplicationUserOtps { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);
                modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDBcontext).Assembly);
            }
        }
    }
