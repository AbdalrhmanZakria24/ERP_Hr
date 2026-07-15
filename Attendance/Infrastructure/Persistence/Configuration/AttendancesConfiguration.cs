using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attendance.Infrastructure.Persistence.Configuration
{
    public class AttendancesConfiguration : IEntityTypeConfiguration<Attendances>
    {
        public void Configure(EntityTypeBuilder<Attendances> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(c => c.PublicId)
                .IsUnique();
            builder.HasIndex(x => new { x.AttendanceDate,x.EmployeeId ,x.TenantId });

            builder.HasOne(x=>x.Shift)
                .WithMany(c=>c.Attendances)
                .HasForeignKey(x=>x.ShiftId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
