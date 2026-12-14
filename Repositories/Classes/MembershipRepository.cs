using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymProject.Repositories.Classes
{
    public class MembershipRepository :  GenericRepository<Memberships> , IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext): base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Memberships>> GetAllMembershipsWithMembersAndPlanAsync(Expression<Func<Memberships, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ?
                await dbContext.Memberships.Include(m => m.Member).Include(p => p.Plan).ToListAsync(ct)
                :                                                                      //filtration
                await dbContext.Memberships.Include(m => m.Member).Include(p => p.Plan).Where(exp).ToListAsync(ct);
                
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
           return await dbContext.Memberships.Where(m => m.Id == memberId && m.EndDate > now).MaxAsync(m => m.EndDate , ct);
        }
        //public async Task<bool> AnyAsync(Expression<Func<Memberships, bool>> expression, CancellationToken ct = default)
        //{
        //    return await dbContext.Memberships.AnyAsync(expression, ct);
        //}
    }
}
