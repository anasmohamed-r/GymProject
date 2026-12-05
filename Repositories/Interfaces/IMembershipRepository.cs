using GymProject.Entites;
using System.Linq.Expressions;

namespace GymProject.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Memberships, bool>> expression, CancellationToken ct = default);
    }
}
