using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymProject.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member> ,IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<string?> GetMemberPhoto(int MemberId, CancellationToken ct = default)
        {
            return dbContext.Members.AsNoTracking().Where(m => m.Id == MemberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
        }

        //public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        //{
        //    return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        //}

        //public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        //{
        //    return await dbContext.Members.FindAsync(id , ct);
        //}

        //public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        //{
        //    dbContext.Members.Add(entity);
        //    return await SaveAsync(ct); 
        //}

        //private async Task<int> SaveAsync(CancellationToken ct = default)
        //{
        //    try
        //    {
        //        return await dbContext.SaveChangesAsync(ct);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //        return 0;
        //    }
        //}

        //public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        //{
        //    return await dbContext.Members.AnyAsync(expression, ct);
        //}

        //public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        //{
        //    return await dbContext.Members.FirstOrDefaultAsync(expression, ct);
        //}

        //public async Task<int> UpdateAsync(CancellationToken ct = default)
        //{
        //    return await SaveAsync(ct);
        //}

        //public Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        //{
        //    dbContext.Members.Remove(member);
        //    return SaveAsync(ct);
        //}
    }
}
