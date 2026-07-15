using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Employee.Infrastructure.Reposatories
{
    public class Reposatory<T> : IReposatory<T> where T : class
    {
        private readonly EmployeeDBContext _dBContext;
        private DbSet<T> _dbSet;

        public Reposatory(EmployeeDBContext dBContext)
        {
            _dBContext = dBContext;
            _dbSet = _dBContext.Set<T>();
        }

        public async Task<T> Create(T entity)
        {
            var response = await _dbSet.AddAsync(entity);

            return response.Entity;
        }

        public void Update(T entity) => _dbSet.Update(entity);
        public void Remove(T entity) => _dbSet.Remove(entity);

        public async Task<IQueryable<T>> GetAsQueryable(
            Expression<Func<T, bool>>? expression = null,
            Expression<Func<T, object>>[]? include = null,
            bool Tracking = true,
            CancellationToken cancellationToken = default
            )
        {
            var data = _dbSet.AsQueryable();

            if( expression is not null )
                data = data.Where( expression );

            if( include is not null)
            {
                foreach( var includeValue in include )
                    data = data.Include( includeValue );
            }

            if (!Tracking)
                data = data.AsNoTracking();

            return data;
        }
        public async Task<IEnumerable<T>> GetAsEnumerable(
            Expression<Func<T, bool>>? expression = null,
            Expression<Func<T, object>>[]? include = null,
            bool Tracking = true,
            CancellationToken cancellationToken = default
            )
        {
            var data = _dbSet.AsQueryable();

            if( expression is not null )
                data = data.Where( expression );

            if( include is not null)
            {
                foreach( var includeValue in include )
                    data = data.Include( includeValue );
            }

            if (!Tracking)
                data = data.AsNoTracking();

            return await data.ToListAsync(cancellationToken);
        }
        public async Task<T?> GetOne(
            Expression<Func<T, bool>>? expression = null,
            Expression<Func<T, object>>[]? include = null,
            bool Tracking = true,
            CancellationToken cancellationToken = default
            )
        {
            var data = _dbSet.AsQueryable();

            if( expression is not null )
                data = data.Where( expression );

            if( include is not null)
            {
                foreach( var includeValue in include )
                    data = data.Include( includeValue );
            }

            if (!Tracking)
                data = data.AsNoTracking();

            return await data.FirstOrDefaultAsync(cancellationToken);
        }
    }
}
