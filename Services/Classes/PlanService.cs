using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using GymProject.Services.Interfaces;
using GymProject.ViewModels.Plan;

namespace GymProject.Services.Classes
{
    public class PlanService : IPlanServices
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository PlanRepo , IMembershipRepository MembershipRepo)
        {
            planRepo = PlanRepo;
            membershipRepo = MembershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(null);

            //Cast from Plan to PlanViewModel
            var PlanVM = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });


            return PlanVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive) return null;
           
            // you can not update Plan Already has Active Memberships
            // so you want to get the memberships => (Has membership or not?)
            var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMemberships) return null;

            //Mapping from Plan to EditPlanViewModel
            EditPlanViewModel PlanVm = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays

            };

            return PlanVm;
        }

        

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            //Get plan from database
            var planDb = await planRepo.GetByIdAsync(id);

            if (planDb is null || !planDb.IsActive) return false;



            var HasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;

            //assign the values from the view model to the entity
            planDb.Price = plan.Price;
            planDb.Description = plan.Description;
            planDb.DurationDays = plan.DurationDays;
            planDb.UpdatedAt = DateTime.Now;
            //Ready to Update 
            //Manual Mapping
            //Update Local [Application]
            // if you Want to Apply Update on DataBase -> SaveChanges() -> DbContext

            var result = await planRepo.UpdateAsync(ct);


            if (result > 0) return true;

            return false;

        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
           var Plan = await planRepo.GetByIdAsync(id, ct);
            if (Plan is null) return false;

            var HasMembership = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMembership) return false;

            //soft delete or toggle activation
            Plan.IsActive = !Plan.IsActive;
            Plan.UpdatedAt = DateTime.Now;

            // Now the changes are applied on the local memory of the application but not on the database yet
            // you must SaveChanges () to apply the changes to the database 
            // we created a method in the repository to save changes to the database => UpdateAsync()

            return await planRepo.UpdateAsync(ct) > 0;
            // > 0 means that the Update is successfull

        }
    }
}
