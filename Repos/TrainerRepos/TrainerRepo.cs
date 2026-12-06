using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repos.TrainerRepos
{
    public class TrainerRepo : ITrainerRepo
    {
        private readonly GymDBcontext context;
        public TrainerRepo(GymDBcontext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync()
        {
            return await context.Trainers
                                .AsNoTracking()
                                .OrderBy(t => t.Name)
                                .ToListAsync();
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await context.Trainers.AnyAsync(t => t.Email == email);
        }

        public async Task<bool> PhoneExistsAsync(string phone)
        {
            return await context.Trainers.AnyAsync(t => t.Phone == phone);
        }

        public async Task AddAsync(Trainer trainer)
        {
            await context.Trainers.AddAsync(trainer);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
