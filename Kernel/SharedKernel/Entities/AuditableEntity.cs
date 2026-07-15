using Kernel.SharedKernel.Interfaces;
namespace Kernel.SharedKernel.Entities
{
    public abstract class AuditableEntity : BaseEntity, IAuditable
    {
        public DateTimeOffset CreatedOnUtc { get; protected set; }

        public DateTimeOffset? ModifiedOnUtc { get; protected set; }
    }
}

