using System.Linq.Expressions;

namespace TenantServisce.Application.Interfaces.IReposatories
{
    public interface IReposatory<T>
    {
        public Task CteateAsync(T entity, CancellationToken cancellationToken);
        public void Update(T entity);
        public void Remove(T entity);

        public Task<IEnumerable<T>> GetAsEnumerable(
            Expression<Func<T, bool>>? exception = null,
            Expression<Func<T, object>>[]? include = null,
            bool Tracking = true,
            CancellationToken cancellationToken = default
            );

        public Task<IQueryable<T>> GetAsQueryable(
           Expression<Func<T, bool>>? exception = null,
           Expression<Func<T, object>>[]? include = null,
           bool Tracking = true,
           CancellationToken cancellationToken = default
           );

        public Task<T?> GetOneAsync
            (
            Expression<Func<T, bool>>? expression = null,
            Expression<Func<T, Object>>[]? include = null,
            bool Tracking = true,
            CancellationToken cancellationToken = default
            );
    }
}
