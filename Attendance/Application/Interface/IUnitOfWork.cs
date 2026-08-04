namespace Attendance.Application.Interface
{
    public interface IUnitOfWork
    {
        public  Task CommiteAsync(CancellationToken cancellationToken);
        public IReposatory<Attendances> Attendancesreposatory { get; }
        public IReposatory<Domain.Entities.Shift> ShiftReposatory { get; }
        public IReposatory<Attendance.Domain.Entities.ShiftAssignment> ShiftAssignmentReposatory { get; }
        public IReposatory<Weekend> WeekendReposatory { get; }
        public IReposatory<Holiday> HolidayReposatory { get; }

        public void Dispose();
    }
}
