using AutoMapper;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.Repos.MemberRepos;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels.Member;

namespace WebApplication1.Services.Classes
{
    public class MemberService : IMemberService
    {
        private const string PhotoError = "The photo couldn't be saved. Use a .jpg, .jpeg or .png file up to 5 MB.";

        private readonly IMemberRepo memberRepo;
        private readonly IMapper mapper;
        private readonly IAttachmentService attachmentService;

        public MemberService(IMemberRepo memberRepo, IMapper mapper, IAttachmentService attachmentService)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.attachmentService = attachmentService;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync()
        {
            var members = await memberRepo.GetAllMembersAsync();
            return mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberViewModel?> GetMemberByIdAsync(int id)
        {
            var member = await memberRepo.GetMemberByIdAsync(id);
            return member == null ? null : mapper.Map<MemberViewModel>(member);
        }

        public async Task<string?> CreateMemberAsync(MemberViewModel model)
        {
            var email = model.Email.Trim();
            var phone = model.Phone.Trim();

            if (await memberRepo.EmailExistsAsync(email))
            {
                return "This email is already registered.";
            }
            if (await memberRepo.PhoneExistsAsync(phone))
            {
                return "This phone number is already registered.";
            }
            if (model.DateOfBirth!.Value.Date > DateTime.Today)
            {
                return "Date of birth can't be in the future.";
            }

            string? photoName = null;
            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                photoName = await UploadPhotoAsync(model.PhotoFile);
                if (photoName == null)
                {
                    return PhotoError;
                }
            }

            var member = new Member
            {
                Name = model.Name.Trim(),
                Email = email,
                Phone = phone,
                DateOfBirth = model.DateOfBirth.Value,
                Gender = model.Gender!.Value,
                Photo = photoName,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street.Trim(),
                    City = model.City.Trim()
                }
            };

            await memberRepo.AddAsync(member);
            await memberRepo.SaveChangesAsync();
            return null;
        }

        public async Task<UpdateMemberViewModel?> GetMemberForEditAsync(int id)
        {
            var member = await memberRepo.GetMemberForUpdateAsync(id);
            return member == null ? null : mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<string?> UpdateMemberAsync(int id, UpdateMemberViewModel model)
        {
            var member = await memberRepo.GetMemberForUpdateAsync(id);
            if (member == null)
            {
                return "This member no longer exists.";
            }

            var email = model.Email.Trim();
            var phone = model.Phone.Trim();

            if (await memberRepo.EmailExistsAsync(email, id))
            {
                return "This email is already registered.";
            }
            if (await memberRepo.PhoneExistsAsync(phone, id))
            {
                return "This phone number is already registered.";
            }

            var oldPhoto = member.Photo;
            string? newPhoto = null;
            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                newPhoto = await UploadPhotoAsync(model.PhotoFile);
                if (newPhoto == null)
                {
                    return PhotoError;
                }
                member.Photo = newPhoto;
            }

            member.Email = email;
            member.Phone = phone;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.Street = model.Street.Trim();
            member.Address.City = model.City.Trim();

            await memberRepo.SaveChangesAsync();

            if (newPhoto != null && !string.IsNullOrEmpty(oldPhoto))
            {
                attachmentService.Delete(oldPhoto, PhotoFolders.Members);
            }
            return default;
        }

        public async Task<string?> DeleteMemberAsync(int id)
        {
            var member = await memberRepo.GetMemberForUpdateAsync(id);
            if (member == null)
            {
                return "This member no longer exists.";
            }

            if (await memberRepo.HasCurrentMembershipAsync(id))
            {
                return "This member has an active or upcoming membership. Cancel it first.";
            }

            memberRepo.Remove(member);
            await memberRepo.SaveChangesAsync();
            return null;
        }

        private async Task<string?> UploadPhotoAsync(IFormFile file)
        {
            await using var stream = file.OpenReadStream();
            return await attachmentService.UploadAsync(stream, file.FileName, PhotoFolders.Members);
        }
    }
}