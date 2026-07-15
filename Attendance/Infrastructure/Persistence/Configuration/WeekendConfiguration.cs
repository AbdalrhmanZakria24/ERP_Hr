using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configuration
{
    public class WeekendConfiguration : IEntityTypeConfiguration<Weekend>
    {
        public void Configure(EntityTypeBuilder<Weekend> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.PublicId)
                .IsUnique();

            builder.HasIndex(x => x.TenantId);
        }
    }
}
