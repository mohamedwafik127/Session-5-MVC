using WebApplication1.Models;

namespace WebApplication1.Repos.MemberRepos
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<bool> EmailExistsAsync(string email, int? excludeMemberId = null);
        Task<bool> PhoneExistsAsync(string phone, int? excludeMemberId = null);
        Task AddAsync(Member member);
        Task SaveChangesAsync();
        Task<Member?> GetMemberByIdAsync(int id);
        Task<Member?> GetMemberForUpdateAsync(int id);
        Task<bool> HasCurrentMembershipAsync(int memberId);
        void Remove(Member member);
    }
}
