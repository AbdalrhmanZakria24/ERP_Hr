using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configuration
{
    public class ShiftAssignmentCOnfiguration : IEntityTypeConfiguration<Attendance.Domain.Entities.ShiftAssignment>
    {
        public void Configure(EntityTypeBuilder<Attendance.Domain.Entities.ShiftAssignment> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.PublicId)
                .IsUnique();

            builder.HasIndex(c => new
            {
                c.TenantId,
                c.EmployeeId,
                c.ShiftId,
                c.FromDate
            }).IsUnique();

            builder.HasOne(c=>c.Shift)
                .WithMany(c=>c.Assignments)
                .HasForeignKey(c => c.ShiftId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
