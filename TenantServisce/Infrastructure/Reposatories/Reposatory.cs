using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq.Expressions;
using TenantServisce.Infrastructure.Persistence;

namespace TenantServisce.Infrastructure.Reposatories
{
    public class Reposatory<T> : IReposatory<T> where T : class
    {
        private readonly TanantDbContext _dbContext;
        public  DbSet<T> _dbset;

        public Reposatory(TanantDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbset = _dbContext.Set<T>();
        }

        public async Task CteateAsync(T entity,CancellationToken cancellationToken) 
            => await _dbset.AddAsync(entity, cancellationToken);

        public void Update(T entity) 
            => _dbset.Update(entity);
        public void Remove(T entity) 
            => _dbset.Remove(entity);

        public async Task<IEnumerable<T>> GetAsEnumerable(
            Expression<Func<T, bool>>? exception = null ,
            Expression<Func<T, object>>[]? include = null ,
            bool Tracking = true,
            CancellationToken cancellationToken = default
            )
        {
            var entities =_dbset.AsQueryable();

            if (exception is not null)
                entities = entities.Where(exception);

            if(include is not null)
            {
                foreach(var entity in include)
                    entities = entities.Include(entity);
            }

            if (!Tracking)
                entities = entities.AsNoTracking();

            return await entities.ToListAsync(cancellationToken);
        }
        public async Task<IQueryable<T>> GetAsQueryable(
            Expression<Func<T, bool>>? exception = null ,
            Expression<Func<T, object>>[]? include = null ,
            bool Tracking = true,
            CancellationToken cancellationToken = default
            )
        {
            var entities =_dbset.AsQueryable();

            if (exception is not null)
                entities = entities.Where(exception);

            if(include is not null)
            {
                foreach(var entity in include)
                    entities = entities.Include(entity);
            }

            if (!Tracking)
                entities = entities.AsNoTracking();

            return  entities;
        }

        public async Task<T?> GetOneAsync
            (
            Expression<Func<T, bool>>? expression = null,
            Expression<Func<T, Object>>[]? include = null,
            bool Tracking = true,
            CancellationToken cancellationToken = default
            )
        {
            var query = _dbset.AsQueryable();

            if (expression is not null)
                query = query.Where(expression);

            if (include is not null)
            {
                foreach (var row in include)
                {
                    query = query.Include(row);
                }
            }

            if (!Tracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(cancellationToken);
        }

    }
}
