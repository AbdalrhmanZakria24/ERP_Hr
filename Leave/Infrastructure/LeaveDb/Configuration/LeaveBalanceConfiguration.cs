using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Leave.Infrastructure.LeaveDb.Configuration
{
    public class LeaveBalanceConfiguration : IEntityTypeConfiguration<LeaveBalance>
    {
        public void Configure(EntityTypeBuilder<LeaveBalance> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.PublicId, x.TenantId });
            builder.HasIndex(x => new {
                x.TenantId,
                x.EmployeeId, });
            builder.HasIndex(x => new
            {
                x.TenantId,
                x.EmployeeId,
                x.LeaveTypeId,
                x.Year
            }).IsUnique();

            builder.HasOne(c=>c.LeaveType)
                .WithMany(c=>c.LeaveBalances)
                .HasForeignKey(x=>x.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
