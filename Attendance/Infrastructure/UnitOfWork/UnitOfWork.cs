namespace Attendance.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AttendanceDBContext _dBContext;
        private readonly IDomainEventDispatcher _domainEvent;

        public UnitOfWork(AttendanceDBContext dBContext,
            IReposatory<Attendances> AttendancesReposatory,
            IReposatory<Domain.Entities.Shift> ShiftReposatory,
            IReposatory<Attendance.Domain.Entities.ShiftAssignment> ShiftAssignmentReposatory,
            IReposatory<Weekend> WeekendReposatory,
            IReposatory<Holiday> HolidayReposatory,
            IDomainEventDispatcher domainEvent)
        {
            _dBContext = dBContext;
            this.Attendancesreposatory = AttendancesReposatory;
            this.ShiftReposatory = ShiftReposatory;
            this.ShiftAssignmentReposatory = ShiftAssignmentReposatory;
            this.WeekendReposatory = WeekendReposatory;
            this.HolidayReposatory = HolidayReposatory;
            _domainEvent = domainEvent;
        }

        public IReposatory<Attendances> Attendancesreposatory { get; }
        public IReposatory<Domain.Entities.Shift> ShiftReposatory { get; }
        public IReposatory<Attendance.Domain.Entities.ShiftAssignment> ShiftAssignmentReposatory { get; }
        public IReposatory<Weekend> WeekendReposatory { get; }
        public IReposatory<Holiday> HolidayReposatory { get; }

        public void Dispose()
        {
            _dBContext.Dispose();
        }

        public async Task CommiteAsync(CancellationToken cancellationToken)
        {
            await _dBContext.SaveChangesAsync(cancellationToken);
            await _domainEvent.DispatchAsync(_dBContext);
        }
    }
}
