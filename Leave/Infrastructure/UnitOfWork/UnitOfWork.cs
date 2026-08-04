namespace Leave.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LeaveDBContext _dBContext;

        public UnitOfWork(IReposatory<LeaveType> LeaveTypeReposatory,
            IReposatory<LeaveBalance> LeaveBalanceReposatory,
            IReposatory<LeaveRequest> LeaveRequestreposatory,
            IReposatory<LeaveApprovalHistory> LeaveApprovalHistoryReposatory,
            LeaveDBContext dBContext)
        {
            this.LeaveTypeReposatory = LeaveTypeReposatory;
            this.LeaveBalanceReposatory = LeaveBalanceReposatory;
            this.LeaveRequestreposatory = LeaveRequestreposatory;
            this.LeaveApprovalHistoryReposatory = LeaveApprovalHistoryReposatory;
            _dBContext = dBContext;
        }

        public IReposatory<LeaveType> LeaveTypeReposatory { get; }
        public IReposatory<LeaveBalance> LeaveBalanceReposatory { get; }
        public IReposatory<LeaveRequest> LeaveRequestreposatory { get; }
        public IReposatory<LeaveApprovalHistory> LeaveApprovalHistoryReposatory { get; }

        public void Dispose()
        {
            _dBContext.Dispose();
        }

        public async Task CommaitAsync(CancellationToken cancellationToken)
        {
            await _dBContext.SaveChangesAsync(cancellationToken);
        }
    }
}
