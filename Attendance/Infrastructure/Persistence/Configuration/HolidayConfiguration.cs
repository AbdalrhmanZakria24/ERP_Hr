using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configuration
{
    public class HolidayConfiguration : IEntityTypeConfiguration<Holiday>
    {
        public void Configure(EntityTypeBuilder<Holiday> builder)
        {
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.PublicId)
                .IsUnique();

            builder.HasIndex(e => new
            {
                e.TenantId,
                e.Name,
                e.Date
            }).IsUnique();

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

        }
    }
}
