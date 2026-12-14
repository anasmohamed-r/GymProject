using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;

namespace GymProject.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer> , ITrainerRepository
    {
        private readonly GymDbContext dbContext;

        public TrainerRepository(GymDbContext dbContext):base(dbContext) 
        {
            this.dbContext = dbContext;
        }
    }
}
