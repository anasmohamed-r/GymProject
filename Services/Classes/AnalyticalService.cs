using GymProject.Repositories.Interfaces;
using GymProject.Services.Interfaces;
using GymProject.ViewModels.AnalyticalModels;

namespace GymProject.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMembershipRepository membershipRepository;
        private readonly IPlanRepository planRepository;

        public AnalyticalService(IMemberRepository memberRepository , ITrainerRepository trainerRepository , IMembershipRepository membershipRepository , IPlanRepository planRepository)
        {
            this.memberRepository = memberRepository;
            this.trainerRepository = trainerRepository;
            this.membershipRepository = membershipRepository;
            this.planRepository = planRepository;
        }
        public async Task<AnalyticalViewModel> GetAnalyticalDataAsunc(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var ActivePlans = await planRepository.GetAllAsync(p => p.IsActive, ct);
            return new AnalyticalViewModel
            {
                TotalMembers = await memberRepository.CountAsync(null, ct),
                TotalTrainers = await trainerRepository.CountAsync(null, ct),
                ActiveMembers = await memberRepository.CountAsync(m => m.MemberSubscription.Any(s => s.StartDate <= DateTime.Now && s.EndDate > DateTime.Now)),
                // UpcomingSessions = await sessionsRepository.CountAsync(s => s.StartDate > now),
                //OngoingSessions = await sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now),
                //CompletedSessions = await sessionRepository.CountAsync(s => s.EndDate <= now)
                ActivePlans = ActivePlans.Count()
            };
        }
    }
}
