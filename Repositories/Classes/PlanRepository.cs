
using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymProject.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext;

        // database connection
        public PlanRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {

            try
            {
                return await dbContext.SaveChangesAsync(ct);
                // SaveChangesAsync Returns Task<int>
                // put it into TryCatch Because it may throw an exception
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }

            
           
        }
    }
}
