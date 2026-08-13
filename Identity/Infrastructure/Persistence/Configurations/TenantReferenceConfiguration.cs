using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations
{
    public class TenantReferenceConfiguration : IEntityTypeConfiguration<TenantReference>
    {
        public void Configure(EntityTypeBuilder<TenantReference> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(t => t.Code)
                .IsUnique();
            builder.HasIndex(x => x.PublicTenantId)
              .IsUnique();

            builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(100);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

        }
    }
}
