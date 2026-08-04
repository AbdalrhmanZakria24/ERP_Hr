using System.Linq.Expressions;

namespace Notification.Application.Interfaces
{
    public interface IReposatory<T>
    {
        public Task<T> Create(T entity, CancellationToken cancellationToken);
        public void Remove(T entity);
        public void Update(T entity);

        public IQueryable<T> GetAsQueryable(
           Expression<Func<T, bool>>? expression = null,
           Expression<Func<T, object>>[]? include = null,
           bool Tracking = true,
           CancellationToken cancellationToken = default
           );

        public Task<IEnumerable<T>> GetAsEnumerable(
           Expression<Func<T, bool>>? expression = null,
           Expression<Func<T, object>>[]? include = null,
           bool Tracking = true,
           CancellationToken cancellationToken = default
           );

        public Task<T?> GetOne(
           Expression<Func<T, bool>>? expression = null,
           Expression<Func<T, object>>[]? include = null,
           bool Tracking = true,
           CancellationToken cancellationToken = default
           );
    }
}
