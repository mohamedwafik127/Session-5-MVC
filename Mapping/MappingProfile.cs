using AutoMapper;
using WebApplication1.Models;
using WebApplication1.ViewModels.Member;
using WebApplication1.ViewModels.Memberships;
using WebApplication1.ViewModels.Plans;
using WebApplication1.ViewModels.Sessions;
using WebApplication1.ViewModels.Trainers;

namespace WebApplication1.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Name));

            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(d => d.ID, o => o.Ignore())
                .ForMember(d => d.Name, o => o.Ignore());

            CreateMap<MemberShip, MemberMembershipViewModel>()
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City))
                .ForMember(d => d.Memberships, o => o.MapFrom(s => s.MemberShips.OrderByDescending(ms => ms.StartDate)));

            CreateMap<Session, SessionViewModel>()
                .ForMember(d => d.TrainerName, o => o.MapFrom(s => s.Trainer.Name));

            CreateMap<Session, UpdateSessionViewModel>()
                .ForMember(d => d.Trainers, o => o.Ignore());

            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));
        }
    }
}