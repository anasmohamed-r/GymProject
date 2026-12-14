using GymProject.Entites;
using System.Linq.Expressions;

namespace GymProject.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan , bool>>? exp,CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        // Task GetByIdAsync(int id);

        Task<int> UpdateAsync(CancellationToken ct = default); //When You Apply SaveChanges() It Returns 1 or 0 - 1 means that there is an Update
    }
}
