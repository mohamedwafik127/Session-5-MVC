using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.ViewModels.Memberships;

namespace WebApplication1.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetCurrentMembershipsAsync();
        Task<IEnumerable<SelectListItem>> GetMemberOptionsAsync();
        Task<IEnumerable<SelectListItem>> GetPlanOptionsAsync();
        Task<string?> CreateMembershipAsync(CreateMembershipViewModel model);
        Task<string?> CancelMembershipAsync(int id);

    }
}
