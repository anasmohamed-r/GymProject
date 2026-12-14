using GymProject.ViewModels.Trainer;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace GymProject.Services.Interfaces
{
    public interface ITrainerServices
    {
        public Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default);

        public Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default);

        public Task<TrainerDetailsViewModel> GetTrainerById(int id, CancellationToken ct);

        public Task<UpdateTrainerViewModel> GetTrainerToUpdateAsync(int id, CancellationToken ct = default);

        public Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default);

        public Task<bool> DeleteAsync(int id, CancellationToken ct = default);

        public Task<TrainerDetailsViewModel> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
    }
}
