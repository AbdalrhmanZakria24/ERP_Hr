namespace Attendance.Infrastructure.Persistence
{
    public class AttendanceDBContext :DbContext
    {
        public AttendanceDBContext(DbContextOptions<AttendanceDBContext> options) :base(options)
        {   
        }

        public DbSet<Attendances> attendances { get; set; }
        public DbSet<Shift> shifts { get; set; }
        public DbSet<ShiftAssignment> shiftAssignments { get; set; }
        public DbSet<Holiday> holidays { get; set; }
        public DbSet<Weekend> weekends { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AttendanceDBContext).Assembly);
        }
    }
}
