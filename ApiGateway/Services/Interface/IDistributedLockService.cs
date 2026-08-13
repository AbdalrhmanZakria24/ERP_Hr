namespace ApiGateway.Services.Interface
{
    public interface IDistributedLockService
    {
        Task<string?> AcquireLockAsync(
            string key,
            TimeSpan expiration);

        Task ReleaseLockAsync(
            string key,
            string lockValue);
    }
}
