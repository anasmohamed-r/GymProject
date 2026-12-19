using GymProject.Entites;
using System.Linq.Expressions;

namespace GymProject.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        //public Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        //public Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);

        //public Task<int> AddAsync(Member entity, CancellationToken ct = default);

        //public Task<bool> CheckEmailPhoneAsync(Expression<Func<Member,bool>> expression , CancellationToken ct = default);

        //public Task<Member?> GetFirstOrDefault(Expression<Func<Member,bool>> expression , CancellationToken ct = default);

        //public Task<int> UpdateAsync(CancellationToken ct = default);

        //public Task<int> DeleteAsync(Member member, CancellationToken ct = default);

        public Task<string?> GetMemberPhoto(int MemberId , CancellationToken ct = default);
    }
}

// int the functions who has return type of Task<int> it will return the number of rows affected in the database, and in the functions who has return type of Task<bool> it will return true if the condition is met and false if not.
