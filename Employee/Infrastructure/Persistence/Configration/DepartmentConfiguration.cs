using Employee.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee.Infrastructure.Persistence.Configration
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(c => c.Id);
            builder.HasIndex(c => c.PublicId);
            builder.HasIndex(c => c.DepartmentCode)
                .IsUnique();
            builder.HasIndex(c => c.IsActive);
            builder.HasIndex(x => x.TenantId);

            builder.Property(c=>c.Name)
                .IsRequired()
                .HasMaxLength(500);
        }
    }
}
