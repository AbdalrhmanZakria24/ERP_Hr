namespace Attendance.Application.Interface
{
    public interface IUnitOfWork
    {
        public  Task CommiteAsync(CancellationToken cancellationToken);
        public IReposatory<Attendances> Attendancesreposatory { get; }
        public IReposatory<Shift> ShiftReposatory { get; }
        public IReposatory<ShiftAssignment> ShiftAssignmentReposatory { get; }
        public IReposatory<Weekend> WeekendReposatory { get; }
        public IReposatory<Holiday> HolidayReposatory { get; }

        public void Dispose();
    }
}
