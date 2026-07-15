using Employee.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee.Infrastructure.Persistence.Configration
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.PublicId);
            builder.HasIndex(e => e.BranchCode)
                .IsUnique();
            builder.HasIndex(e => e.IsActive);
            builder.HasIndex(x => x.TenantId);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Address)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}
