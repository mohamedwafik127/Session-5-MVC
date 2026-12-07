using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Models;
using WebApplication1.Repos.MemberRepos;
using WebApplication1.Repos.MembershipRepos;
using WebApplication1.Repos.PlanRepos;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Memberships;

namespace WebApplication1.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepo membershipRepo;
        private readonly IMemberRepo memberRepo;
        private readonly IplanRepo planRepo;
        private readonly IMapper mapper;

        public MembershipService(IMembershipRepo membershipRepo, IMemberRepo memberRepo,
                                 IplanRepo planRepo, IMapper mapper)
        {
            this.membershipRepo = membershipRepo;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetCurrentMembershipsAsync()
        {
            var memberships = await membershipRepo.GetCurrentMembershipsAsync();
            return mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<SelectListItem>> GetMemberOptionsAsync()
        {
            var members = await memberRepo.GetAllMembersAsync();

            return members.OrderBy(m => m.Name).Select(m => new SelectListItem
            {
                Value = m.ID.ToString(),
                Text = $"{m.Name} ({m.Phone})"
            }).ToList();
        }

        public async Task<IEnumerable<SelectListItem>> GetPlanOptionsAsync()
        {
            var plans = await planRepo.GetAllPlansAsync();
            return plans.Where(p => p.IsActive).Select(p => new SelectListItem
            {
                Value = p.ID.ToString(),
                Text = $"{p.Name} · {p.DurationInDays} days"
            }).ToList();
        }

        public async Task<string?> CreateMembershipAsync(CreateMembershipViewModel model)
        {
            var memberId = model.MemberID!.Value;
            var planId = model.PlanID!.Value;

            if (!await membershipRepo.MemberExistsAsync(memberId))
            {
                return "The selected member doesn't exist.";
            }

            var plan = await planRepo.GetPlanByIdAsync(planId);
            if (plan == null)
            {
                return "The selected plan doesn't exist.";
            }
            if (!plan.IsActive)
            {
                return "This plan is inactive and can't be sold.";
            }

            var start = (model.StartDate ?? DateTime.Today).Date;
            if (start < DateTime.Today)
            {
                return "Start date can't be in the past.";
            }

            var latestEnd = await membershipRepo.GetLatestEndDateAsync(memberId);
            if (latestEnd != null && latestEnd.Value > start)
            {
                start = latestEnd.Value;
            }

            var membership = new MemberShip
            {
                MemberID = memberId,
                PlanID = planId,
                StartDate = start,
                EndDate = start.AddDays(plan.DurationInDays)
            };

            await membershipRepo.AddAsync(membership);
            await membershipRepo.SaveChangesAsync();
            return null;
        }

        public async Task<string?> CancelMembershipAsync(int id)
        {
            var membership = await membershipRepo.GetCurrentMembershipByIdAsync(id);
            if (membership == null)
            {
                return "There is no current membership to cancel.";
            }

            if (membership.StartDate > DateTime.Now)
            {
                membershipRepo.Remove(membership);
            }
            else
            {
                membership.EndDate = DateTime.Now;
            }

            await membershipRepo.SaveChangesAsync();
            return null;
        }
    }
}