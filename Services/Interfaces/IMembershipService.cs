using GymProject.ViewModels.Membership;

namespace GymProject.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetPlanDropDownAsync(CancellationToken ct = default);

        Task<IEnumerable<MemberSelectListViewModel>> GetMemberDropDownAsync(CancellationToken ct = default);

        Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default);

        Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default);
    }
}
