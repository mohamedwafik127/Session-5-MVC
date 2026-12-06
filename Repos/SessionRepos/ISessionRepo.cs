using WebApplication1.Models;

namespace WebApplication1.Repos.SessionRepos
{
    public interface ISessionRepo
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync();
        Task<Session?> GetByIdWithTrainerAsync(int id);
        Task<Session?> GetByIdAsync(int id);
        Task<IEnumerable<Trainer>> GetTrainersAsync();
        Task<bool> TrainerExistsAsync(int trainerId);
        Task<bool> TrainerIsBusyAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null);
        Task AddAsync(Session session);
        void Remove(Session session);
        Task SaveChangesAsync();
    }
}
