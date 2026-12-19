using GymProject.Entites;
using System.Linq.Expressions;

namespace GymProject.Repositories.Interfaces
{
    // We Put A Constraint to make sure that the class That will inhert from TEntity Should be BaseEntity (means that it have id ,CreatedAt , UpdatedAt)
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        public Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);

        public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);

        public Task<int> AddAsync(TEntity entity, CancellationToken ct = default);

        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default);

        public Task<TEntity?> GetFirstOrDefault(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default);

        public Task<int> UpdateAsync(CancellationToken ct = default);

        public Task<int> DeleteAsync(TEntity member, CancellationToken ct = default);

        public Task<int> CountAsync(Expression<Func<TEntity, bool>>? exp, CancellationToken ct = default);
    }
}
