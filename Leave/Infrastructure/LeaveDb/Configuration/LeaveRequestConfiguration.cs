using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Leave.Infrastructure.LeaveDb.Configuration
{
    public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
    {
        public void Configure(EntityTypeBuilder<LeaveRequest> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.PublicId, x.TenantId });
            builder.HasIndex(x => new {
                x.TenantId,
                x.EmployeeId,
            });
            builder.HasIndex(x => new {
                x.TenantId,
                x.EmployeeId,
                x.StartDate,
                x.EndDate
            });
            builder.HasIndex(x => new
            {
                x.TenantId,
                x.Status
            });
            builder.HasIndex(x => new
            {
                x.TenantId,
                x.LeaveTypeId
            });

            builder.HasOne(x=>x.LeaveType)
                .WithMany(x=>x.LeaveRequests)
                .HasForeignKey(x=>x.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
