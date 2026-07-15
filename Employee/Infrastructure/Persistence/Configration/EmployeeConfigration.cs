using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee.Infrastructure.Persistence.Configration
{
    public class EmployeeConfigration : IEntityTypeConfiguration<Employee.Domain.Entities.Employee>
    {
        public void Configure(EntityTypeBuilder<Employee.Domain.Entities.Employee> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.PublicId);

            builder.HasIndex(e => e.EmployeeCode)
                .IsUnique();

            builder.HasIndex(e => e.NationalId)
                .IsUnique();

            builder.HasIndex(e => e.DepartmentId);
            builder.HasIndex(e => e.BranchId);
            builder.HasIndex(e => e.IsDeleted);
            builder.HasIndex(x => x.TenantId);

            builder.HasOne(c=>c.Department)
                .WithMany(c => c.Employees)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c=>c.Position)
                .WithMany(c => c.Employees)
                .HasForeignKey(c => c.PositionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c=>c.Branch)
                .WithMany(c => c.Employees)
                .HasForeignKey(c => c.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(e => e.EmployeeCode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.MiddleName)
                .HasMaxLength(100);

            builder.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(256);

        }
    }
}
