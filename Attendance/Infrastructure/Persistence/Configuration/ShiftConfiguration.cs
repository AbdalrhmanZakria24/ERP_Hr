using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configuration
{
    public class ShiftConfiguration : IEntityTypeConfiguration<Domain.Entities.Shift>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Shift> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.PublicId)
                .IsUnique();

            builder.HasIndex(c => new { c.TenantId, c.Name })
                .IsUnique();

            builder.Property(c => c.Name)
                .HasMaxLength(100)
                .IsRequired();
            builder.HasIndex(c => c.IsNightShift);
        }
    }
}
