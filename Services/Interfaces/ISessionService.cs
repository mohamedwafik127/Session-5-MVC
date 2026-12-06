using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.ViewModels.Sessions;

namespace WebApplication1.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync();
        Task<SessionViewModel?> GetSessionAsync(int id);
        Task<IEnumerable<SelectListItem>> GetTrainerOptionsAsync();
        Task<string?> CreateSessionAsync(CreateSessionViewModel model);
        Task<UpdateSessionViewModel?> GetSessionForEditAsync(int id);
        Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel model);

        Task<string?> DeleteSessionAsync(int id);
    }
}
