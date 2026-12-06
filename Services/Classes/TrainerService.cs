using AutoMapper;
using WebApplication1.Models;
using WebApplication1.Repos.TrainerRepos;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Trainers;

namespace WebApplication1.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepo trainerRepo;
        private readonly IMapper mapper;
        public TrainerService(ITrainerRepo trainerRepo, IMapper mapper)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync()
        {
            var trainers = await trainerRepo.GetAllTrainersAsync();
            return mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<string?> CreateTrainerAsync(TrainerViewModel model)
        {
            var email = model.Email.Trim();
            var phone = model.Phone.Trim();

            if (await trainerRepo.EmailExistsAsync(email))
            {
                return "This email is already registered.";
            }
            if (await trainerRepo.PhoneExistsAsync(phone))
            {
                return "This phone number is already registered.";
            }
            if (model.DateOfBirth!.Value.Date > DateTime.Today)
            {
                return "Date of birth can't be in the future.";
            }

            var trainer = new Trainer
            {
                Name = model.Name.Trim(),
                Email = email,
                Phone = phone,
                DateOfBirth = model.DateOfBirth.Value,
                Gender = model.Gender!.Value,
                Specialty = model.Specialty.Trim(),
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street.Trim(),
                    City = model.City.Trim()
                }
            };

            await trainerRepo.AddAsync(trainer);
            await trainerRepo.SaveChangesAsync();
            return null;
        }
    }
}
