using WebApplication1.Models;

namespace WebApplication1.Repos.MembershipRepos
{
    public interface IMembershipRepo
    {
        Task<IEnumerable<MemberShip>> GetCurrentMembershipsAsync();
        Task<bool> MemberExistsAsync(int memberId);
        Task<DateTime?> GetLatestEndDateAsync(int memberId);
        Task AddAsync(MemberShip membership);
        Task SaveChangesAsync();

    }
}
