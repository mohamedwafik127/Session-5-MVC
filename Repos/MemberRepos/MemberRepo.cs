using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repos.MemberRepos
{
    public class MemberRepo : IMemberRepo
    {
        private readonly GymDBcontext context;
        public MemberRepo(GymDBcontext context)
        {
            this.context = context;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await context.Members
                        .OrderByDescending(m => m.JoinDate)
                        .AsNoTracking()
                        .ToListAsync();
        }
        public async Task<bool> EmailExistsAsync(string email, int? excludeMemberId = null)
        {
            return await context.Members.AnyAsync(m =>
                m.Email == email && (excludeMemberId == null || m.ID != excludeMemberId));
        }
        public async Task<bool> PhoneExistsAsync(string phone, int? excludeMemberId = null)
        {
            return await context.Members.AnyAsync(m =>
                m.Phone == phone && (excludeMemberId == null || m.ID != excludeMemberId));
        }
        public async Task AddAsync(Member member)
        {
            await context.Members.AddAsync(member);
        }
        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await context.Members
                                .AsNoTracking()
                                .Include(m => m.MemberShips)
                                .ThenInclude(ms => ms.Plan)
                                .FirstOrDefaultAsync(m => m.ID == id);
        }
        public async Task<Member?> GetMemberForUpdateAsync(int id)
        {
            return await context.Members.FirstOrDefaultAsync(m => m.ID == id);
        }
        public async Task<bool> HasCurrentMembershipAsync(int memberId)
        {
            return await context.MemberShips.AnyAsync(ms =>
                ms.MemberID == memberId && ms.EndDate > DateTime.Now);
        }
        public void Remove(Member member)
        {
            context.Members.Remove(member);
        }
    }
}
