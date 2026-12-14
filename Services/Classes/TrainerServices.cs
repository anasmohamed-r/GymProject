using AutoMapper;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using GymProject.Services.Interfaces;
using GymProject.ViewModels.Member;
using GymProject.ViewModels.Trainer;

namespace GymProject.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly IGenericRepository<Trainer> trainerRepo;
        private readonly IMapper mapper;

        public TrainerServices(IGenericRepository<Trainer> trainerRepo , IMapper mapper)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
        }

        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if(await trainerRepo.AnyAsync(t => t.Email == createTrainer.Email))
            {
                return false;
            }
            if(await trainerRepo.AnyAsync(t => t.Phone == createTrainer.Phone))
            {
                return false;
            }

            var Trainer = mapper.Map<Trainer>(createTrainer);

            return await trainerRepo.AddAsync(Trainer , ct) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
          var trainer =   await trainerRepo.GetFirstOrDefault(t => t.Id == id, ct);

            if (trainer is null) {

                return false;
            }

            // we need to check if Trainer has Any Sessions
            //var flag = await trainerRepo.AnyAsync(t => t.Id == id );

            return await trainerRepo.DeleteAsync(trainer, ct) > 0;


        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var Trainers = await trainerRepo.GetAllAsync(ct);

            var TrainerVm = mapper.Map<IEnumerable<TrainerViewModel>>(Trainers);

            return TrainerVm;
        }

        public async Task<TrainerDetailsViewModel> GetTrainerById(int id, CancellationToken ct)
        {
           var Trainer =  await trainerRepo.GetByIdAsync(id, ct);

            if (Trainer is null) return null;

            var TrainerVm = mapper.Map<TrainerDetailsViewModel>(Trainer);

            return TrainerVm;
        }

        public async Task<TrainerDetailsViewModel> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return null;

            
            var trainerVm = new TrainerDetailsViewModel()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender.ToString(),
                DateOfBirth = trainer.DateOfBirth.ToString(),
                Address = $"{trainer.Address.street} , {trainer.Address.city} , {trainer.Address.BuildingNumber}"
            };
            return trainerVm;
        }

        public async Task<UpdateTrainerViewModel> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var Trainer = await trainerRepo.GetByIdAsync(id, ct);

            if (Trainer is null) return null;

            var TrainerVm = mapper.Map<UpdateTrainerViewModel>(Trainer);

            return TrainerVm;
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id , ct);

            if (trainer is null) return false;

            if(await trainerRepo.AnyAsync(t => t.Email == updateTrainer.Email))
            {
                return false;
            }

            if(await trainerRepo.AnyAsync(t => t.Phone == updateTrainer.Phone))
            {
                return false;
            }

            var trainerVm = mapper.Map(updateTrainer, trainer);

            return await trainerRepo.UpdateAsync(ct) > 0;
        }
    }
}
