using WebApplication1.Models;

namespace WebApplication1.Repos.TrainerRepos
{
    public interface ITrainerRepo
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync();
        Task<bool> EmailExistsAsync(string email);
        Task<bool> PhoneExistsAsync(string phone);
        Task AddAsync(Trainer trainer);
        Task SaveChangesAsync();
    }
}
