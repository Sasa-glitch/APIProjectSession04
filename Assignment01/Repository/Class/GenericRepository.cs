using Assignment04.Contexts;
using Assignment04.Entities;
using Assignment04.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Assignment04.Repository.Class
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly ClinicDbContext _context;

        public GenericRepository(ClinicDbContext context)
        {
            _context = context;
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            await _context.Set<TEntity>().AddAsync(entity, ct);
            return await SaveAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _context.Set<TEntity>().Remove(entity);
            return await SaveAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        {
            return await _context.Set<TEntity>().FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _context.Update(entity);
            return await SaveAsync();
        }

        private async Task<int> SaveAsync()
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch(Exception ex) 
            {
                Console.WriteLine($"An error happened while saving changes to context : {ex.Message}");
                return 0;
            }
        }
    }
}
