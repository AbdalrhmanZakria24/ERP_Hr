using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Leave.Infrastructure.LeaveDb.Configuration
{
    public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
    {
        public void Configure(EntityTypeBuilder<LeaveType> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.PublicId, x.TenantId }).IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.Name }).IsUnique();

        }
    }
}
