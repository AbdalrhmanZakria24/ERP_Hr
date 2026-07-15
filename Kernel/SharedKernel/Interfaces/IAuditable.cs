namespace Kernel.SharedKernel.Interfaces
{
    public interface IAuditable
    {
        DateTimeOffset CreatedOnUtc { get; }

        DateTimeOffset? ModifiedOnUtc { get; }
    }
}
