using WebApplication1.ViewModels.Trainers;

namespace WebApplication1.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync();
        Task<string?> CreateTrainerAsync(TrainerViewModel model);
    }
}
