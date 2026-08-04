using Kernel.SharedKernel.Interfaces;
namespace Kernel.SharedKernel.Entities
{
    public abstract class AuditableEntity : BaseEntity, IAuditable
    {
        public DateTimeOffset CreatedOnUtc { get; protected set; } = DateTimeOffset.UtcNow;

        public DateTimeOffset? ModifiedOnUtc { get; protected set; }
    }
}

