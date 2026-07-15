using Kernel.SharedKernel.Events;

namespace Kernel.SharedKernel.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; protected set; }

        public Guid PublicId { get; protected set; } = Guid.NewGuid();

        private readonly List<IDomainEvent> _domainEvents = [];

        public IReadOnlyCollection<IDomainEvent> domainEvents => _domainEvents.AsReadOnly();

        protected BaseEntity()
        {
            PublicId = Guid.NewGuid();
        }

        public void RaiseDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
