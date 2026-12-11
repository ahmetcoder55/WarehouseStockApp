using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WarehouseStockApp.DataAccess.Abstract.Repositories;
using WarehouseStockApp.Entities.Models.Abstract;

namespace WarehouseStockApp.DataAccess.Concrete.Repositories
{
    public class GenericRepository<TEntity, TContext> : IGenericRepository<TEntity>
    where TEntity : class, IEntity
    where TContext : DbContext
    {
        protected readonly TContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepository(TContext context)
        {
            _context = context;
            _dbSet=_context.Set<TEntity>();
        }

        public async Task AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task<List<TEntity>> GetAllAsync(Expression<Func<TEntity, bool>>? filter = null)
        {
            if (filter != null)
            {
                var query=_dbSet.Where(filter);
                return await query.ToListAsync();
            }
            return await _dbSet.ToListAsync();
        }

        public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter)
        {
            return await _dbSet.Where(filter).SingleOrDefaultAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public void Update(TEntity entity)
        {
           _dbSet.Update(entity);
        }
    }
}