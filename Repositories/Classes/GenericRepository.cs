using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymProject.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext dbContext;

        public GenericRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public  Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Add(entity);

            return SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
           return await dbContext.Set<TEntity>().AnyAsync(expression, ct);
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ? await dbContext.Set<TEntity>().CountAsync(ct) :
                await dbContext.Set<TEntity>().CountAsync(exp, ct);
        }

        public Task<int> DeleteAsync(TEntity member, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Remove(member);
            return SaveAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }

        public async Task<TEntity?> GetFirstOrDefault(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FirstOrDefaultAsync(expression, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
