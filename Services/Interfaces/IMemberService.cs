using GymProject.ViewModels.Member;

namespace GymProject.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default);

        Task<UpdateViewModel> GetMemberToUpdateAsync(int id , CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id ,UpdateViewModel updateModel, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);

        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
