using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Models;
using WebApplication1.Repos.SessionRepos;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Sessions;

namespace WebApplication1.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepo sessionRepo;
        private readonly IMapper mapper;
        public SessionService(ISessionRepo sessionRepo, IMapper mapper)
        {
            this.sessionRepo = sessionRepo;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync()
        {
            var sessions = await sessionRepo.GetAllWithTrainerAsync();
            return mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionAsync(int id)
        {
            var session = await sessionRepo.GetByIdWithTrainerAsync(id);
            return session == null ? null : mapper.Map<SessionViewModel>(session);
        }

        public async Task<IEnumerable<SelectListItem>> GetTrainerOptionsAsync()
        {
            var trainers = await sessionRepo.GetTrainersAsync();
            return trainers.Select(t => new SelectListItem
            {
                Value = t.ID.ToString(),
                Text = t.Name
            }).ToList();
        }

        public async Task<string?> CreateSessionAsync(CreateSessionViewModel model)
        {
            var start = model.StartDate!.Value;
            var end = model.EndDate!.Value;
            var trainerId = model.TrainerID!.Value;

            var error = await ValidateScheduleAsync(trainerId, start, end, null);
            if (error != null)
            {
                return error;
            }

            var session = new Session
            {
                Description = model.Description.Trim(),
                Capacity = model.Capacity!.Value,
                StartDate = start,
                EndDate = end,
                TrainerID = trainerId
            };

            await sessionRepo.AddAsync(session);
            await sessionRepo.SaveChangesAsync();
            return null;
        }

        public async Task<UpdateSessionViewModel?> GetSessionForEditAsync(int id)
        {
            var session = await sessionRepo.GetByIdAsync(id);

            if (session == null || session.StartDate <= DateTime.Now)
            {
                return null;
            }
            return mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<string?> UpdateSessionAsync(int id, UpdateSessionViewModel model)
        {
            var session = await sessionRepo.GetByIdAsync(id);
            if (session == null)
            {
                return "This session no longer exists.";
            }

            if (session.StartDate <= DateTime.Now)
            {
                return "Only sessions that haven't started yet can be edited.";
            }

            var start = model.StartDate!.Value;
            var end = model.EndDate!.Value;
            var trainerId = model.TrainerID!.Value;

            var error = await ValidateScheduleAsync(trainerId, start, end, id);
            if (error != null)
            {
                return error;
            }

            session.Description = model.Description.Trim();
            session.TrainerID = trainerId;
            session.StartDate = start;
            session.EndDate = end;

            await sessionRepo.SaveChangesAsync();
            return null;
        }

        public async Task<string?> DeleteSessionAsync(int id)
        {
            var session = await sessionRepo.GetByIdAsync(id);
            if (session == null)
            {
                return "This session no longer exists.";
            }

            if (session.StartDate <= DateTime.Now)
            {
                return "Only upcoming sessions can be deleted.";
            }

            sessionRepo.Remove(session);
            await sessionRepo.SaveChangesAsync();
            return null;
        }

        private async Task<string?> ValidateScheduleAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId)
        {
            if (start <= DateTime.Now)
            {
                return "Start date must be in the future.";
            }
            if (end <= start)
            {
                return "End date must be after the start date.";
            }
            if (!await sessionRepo.TrainerExistsAsync(trainerId))
            {
                return "The selected trainer doesn't exist.";
            }
            if (await sessionRepo.TrainerIsBusyAsync(trainerId, start, end, excludeSessionId))
            {
                return "This trainer already has a session at that time.";
            }
            return null;
        }
    }
}
