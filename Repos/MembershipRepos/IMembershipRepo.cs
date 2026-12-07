using WebApplication1.Models;

namespace WebApplication1.Repos.MembershipRepos
{
    public interface IMembershipRepo
    {
        Task<IEnumerable<MemberShip>> GetCurrentMembershipsAsync();
        Task<MemberShip?> GetCurrentMembershipByIdAsync(int id);
        Task<bool> MemberExistsAsync(int memberId);
        Task<DateTime?> GetLatestEndDateAsync(int memberId);
        Task AddAsync(MemberShip membership);
        void Remove(MemberShip membership);
        Task SaveChangesAsync();

    }
}
