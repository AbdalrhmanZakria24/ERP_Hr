using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP_Hr.src.Services.Identity.Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(c => c.FirstName)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(c => c.LastName)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(c => c.IsActive)
                .HasDefaultValue(true);

        }
    }
}
