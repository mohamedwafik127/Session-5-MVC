using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repos.MembershipRepos
{
    public class MembershipRepo : IMembershipRepo
    {
        private readonly GymDBcontext context;
        public MembershipRepo(GymDBcontext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<MemberShip>> GetCurrentMembershipsAsync()
        {
            return await context.MemberShips
                                .AsNoTracking()
                                .Include(ms => ms.Member)
                                .Include(ms => ms.Plan)
                                .Where(ms => ms.EndDate >= DateTime.Now)
                                .OrderBy(ms => ms.EndDate)
                                .ToListAsync();
        }

        public async Task<bool> MemberExistsAsync(int memberId)
        {
            return await context.Members.AnyAsync(m => m.ID == memberId);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId)
        {
            return await context.MemberShips
                                .Where(ms => ms.MemberID == memberId && ms.EndDate > DateTime.Now)
                                .MaxAsync(ms => (DateTime?)ms.EndDate);
        }
        public async Task<MemberShip?> GetCurrentMembershipByIdAsync(int id)
        {
            return await context.MemberShips.FirstOrDefaultAsync(ms => ms.ID == id && ms.EndDate > DateTime.Now);
        }

        public void Remove(MemberShip membership)
        {
            context.MemberShips.Remove(membership);
        }
        public async Task AddAsync(MemberShip membership)
        {
            await context.MemberShips.AddAsync(membership);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
