using GymProject.Entites;
using System.Linq.Expressions;

namespace GymProject.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        public Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        public Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);

        public Task<int> AddAsync(Member entity, CancellationToken ct = default);

        public Task<bool> CheckEmailPhoneAsync(Expression<Func<Member,bool>> expression , CancellationToken ct = default);

        public Task<Member?> GetFirstOrDefault(Expression<Func<Member,bool>> expression , CancellationToken ct = default);

        public Task<int> UpdateAsync(CancellationToken ct = default);

        public Task<int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
