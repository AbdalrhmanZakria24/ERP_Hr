namespace Leave.Application.Interfaces
{
    public interface IUnitOfWork
    {
        public Task CommaitAsync(CancellationToken cancellationToken);
        public IReposatory<LeaveType> LeaveTypeReposatory { get; }
        public IReposatory<LeaveBalance> LeaveBalanceReposatory { get; }
        public IReposatory<LeaveRequest> LeaveRequestreposatory { get; }
        public IReposatory<LeaveApprovalHistory> LeaveApprovalHistoryReposatory { get; }
    }
}
