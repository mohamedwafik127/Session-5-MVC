using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repos.PlanRepos
{
    public class PlanRepo : IplanRepo
    {
        private GymDBcontext _context;

        public PlanRepo(GymDBcontext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync()
        {
            var plans = await _context.Plans
                                     .AsNoTracking()
                                     .OrderByDescending(p => p.IsActive)
                                     .ThenBy(p => p.Price)
                                     .ToListAsync();
            return plans;
        }

        public async Task<Plan?> GetPlanByIdAsync(int id)
        {
            return await _context.Plans.FindAsync(id);
        }

        public async Task<bool> HasLiveMembershipsAsync(int planId)
        {
            return await _context.MemberShips.AnyAsync(m => m.PlanID == planId && m.EndDate > DateTime.Now);

        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

