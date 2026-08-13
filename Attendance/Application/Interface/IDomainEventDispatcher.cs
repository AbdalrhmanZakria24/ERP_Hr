namespace Attendance.Application.Interface
{
    public interface IDomainEventDispatcher
    {
       public Task DispatchAsync(DbContext dbContext);
    }
}
