namespace Attendance.Infrastructure.Persistence
{
    public class AttendanceDBContext :DbContext
    {
        public AttendanceDBContext(DbContextOptions<AttendanceDBContext> options) :base(options)
        {   
        }

        public DbSet<Attendances> attendances { get; set; }
        public DbSet<Domain.Entities.Shift> shifts { get; set; }
        public DbSet<Attendance.Domain.Entities.ShiftAssignment> shiftAssignments { get; set; }
        public DbSet<Holiday> holidays { get; set; }
        public DbSet<Weekend> weekends { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AttendanceDBContext).Assembly);
        }
    }
}
