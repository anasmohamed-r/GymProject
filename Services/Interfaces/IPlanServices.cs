using GymProject.ViewModels.Plan;

namespace GymProject.Services.Interfaces
{
    public interface IPlanServices
    {
        public Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        public Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);

        public Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default);

        public Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
