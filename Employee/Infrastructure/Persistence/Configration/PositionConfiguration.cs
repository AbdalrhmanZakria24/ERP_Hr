
using Employee.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee.Infrastructure.Persistence.Configration
{
    public class PositionConfiguration : IEntityTypeConfiguration<Position>
    {
        public void Configure(EntityTypeBuilder<Position> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.PublicId);
            builder.HasIndex(e => e.PositionCode)
                .IsUnique();
            builder.HasIndex(e => e.IsActive);
            builder.HasIndex(x => x.TenantId);

            builder.Property(c=>c.Name)
                .IsRequired()
                .HasMaxLength(100);            
        }
    }
}
