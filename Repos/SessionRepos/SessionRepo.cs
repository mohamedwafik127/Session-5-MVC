using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Repos.SessionRepos
{
    public class SessionRepo : ISessionRepo
    {
        private readonly GymDBcontext context;
        public SessionRepo(GymDBcontext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync()
        {
            return await context.Sessions
                                .AsNoTracking()
                                .Include(s => s.Trainer)
                                .OrderByDescending(s => s.StartDate)
                                .ToListAsync();
        }

        public async Task<Session?> GetByIdWithTrainerAsync(int id)
        {
            return await context.Sessions
                                .AsNoTracking()
                                .Include(s => s.Trainer)
                                .FirstOrDefaultAsync(s => s.ID == id);
        }

        public async Task<Session?> GetByIdAsync(int id)
        {
            return await context.Sessions.FindAsync(id);
        }

        public async Task<IEnumerable<Trainer>> GetTrainersAsync()
        {
            return await context.Trainers
                                .AsNoTracking()
                                .OrderBy(t => t.Name)
                                .ToListAsync();
        }

        public async Task<bool> TrainerExistsAsync(int trainerId)
        {
            return await context.Trainers.AnyAsync(t => t.ID == trainerId);
        }

        public async Task<bool> TrainerIsBusyAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null)
        {
            return await context.Sessions.AnyAsync(s =>
                s.TrainerID == trainerId &&
                (excludeSessionId == null || s.ID != excludeSessionId) &&
                s.StartDate < end &&
                s.EndDate > start);
        }

        public async Task AddAsync(Session session)
        {
            await context.Sessions.AddAsync(session);
        }

        public void Remove(Session session)
        {
            context.Sessions.Remove(session);
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
