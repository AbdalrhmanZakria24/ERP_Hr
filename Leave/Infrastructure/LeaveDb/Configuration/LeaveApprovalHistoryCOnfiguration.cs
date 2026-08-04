using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Leave.Infrastructure.LeaveDb.Configuration
{
    public class LeaveApprovalHistoryCOnfiguration : IEntityTypeConfiguration<LeaveApprovalHistory>
    {
        public void Configure(EntityTypeBuilder<LeaveApprovalHistory> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.PublicId, x.TenantId });
            builder.HasIndex(x => new
            {
                x.TenantId,
                x.LeaveRequestId
            });

            builder.HasOne(x => x.LeaveRequest)
       .WithMany(x => x.leaveApprovalHistories)
       .HasForeignKey(x => x.LeaveRequestId)
       .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
