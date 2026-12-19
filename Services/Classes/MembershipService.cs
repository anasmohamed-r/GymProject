using AutoMapper;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using GymProject.Services.Interfaces;
using GymProject.ViewModels.Membership;

namespace GymProject.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository membershipRepo;
        private readonly IGenericRepository<Member> memberRepo;
        private readonly IPlanRepository planRepo;
        private readonly IMapper mapper;

        public MembershipService(IMembershipRepository membershipRepo, IGenericRepository<Member> memberRepo, IPlanRepository planRepo ,IMapper mapper)
        {
            this.membershipRepo = membershipRepo;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberShip = await membershipRepo.GetAllMembershipsWithMembersAndPlanAsync(ct : ct);

            var MembershipVM = mapper.Map<IEnumerable<MembershipViewModel>>(memberShip);

            return MembershipVM;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberDropDownAsync(CancellationToken ct = default)
        {
            var member = await memberRepo.GetAllAsync(ct);

            var memberSelectListViewModel = mapper.Map<IEnumerable<MemberSelectListViewModel>>(member);

            return memberSelectListViewModel;
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlanDropDownAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(p => p.IsActive == true , ct);

            var PlanSelectViewModel = mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);

            return PlanSelectViewModel;
        }


        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if (!await memberRepo.AnyAsync(m => m.Id == createMembership.MemberId, ct)) return false;

            var plan = await planRepo.GetByIdAsync(createMembership.PlanId , ct);
            if (plan is null || !plan.IsActive) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;

            if (startDate.Date < DateTime.Now.Date) return false;

            var LatestEndDate = await membershipRepo.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now);

            if(LatestEndDate.HasValue && startDate < LatestEndDate.Value)
                startDate = LatestEndDate.Value;

            var membership = new Memberships()
            {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await membershipRepo.AddAsync(membership , ct) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var result = await membershipRepo.GetFirstOrDefault(m => m.Id == id, ct);
            if (result is null) return false;

            if (result.StartDate > DateTime.Now)
            {
                return await membershipRepo.DeleteAsync(result , ct) > 0;
            }
            else
            {
                result.StartDate = DateTime.Now;
                result.UpdatedAt = DateTime.Now;
                return await membershipRepo.UpdateAsync(ct) > 0;
            }
        }
    }
}
