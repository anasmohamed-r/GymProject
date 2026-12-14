using GymProject.Entites;
using System.Linq.Expressions;

namespace GymProject.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Memberships>
    {
        //Task<bool> AnyAsync(Expression<Func<Memberships, bool>> expression, CancellationToken ct = default);
        // this Expression is used For The Search Bar
        Task<IEnumerable<Memberships>> GetAllMembershipsWithMembersAndPlanAsync(Expression<Func<Memberships,bool>>? exp = default, CancellationToken ct = default);

        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
       
    }
}
