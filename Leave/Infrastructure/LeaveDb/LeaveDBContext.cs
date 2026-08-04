using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Options;

namespace Leave.Infrastructure.LeaveDb
{
    public class LeaveDBContext : DbContext
    {
        public LeaveDBContext(DbContextOptions<LeaveDBContext> options) : base(options)
        {
        }

        public DbSet<LeaveBalance> leaveBalances { get; set; }
        public DbSet<LeaveType> leaveTypes { get; set; }
        public DbSet<LeaveRequest> leaveRequests { get; set; }
        public DbSet<LeaveApprovalHistory> leaveApprovalHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LeaveDBContext).Assembly);
        }
    }
}
