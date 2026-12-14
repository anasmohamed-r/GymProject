using AutoMapper;
using GymProject.Entites;
using GymProject.ViewModels.Member;
using GymProject.ViewModels.Membership;
using GymProject.ViewModels.Trainer;

namespace GymProject.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            MembershipMapping();
            TrainerMapping();
        }

        private void MemberMapping() {
            CreateMap<Member, MemberViewModel>()
                     .ForMember(m => m.Gender , opt => opt.MapFrom(s => s.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                    .ForMember(m => m.Address , opt => opt.MapFrom(s => new Address()
                    {
                        BuildingNumber = s.BuildingNumber,
                        city = s.City,
                        street = s.Street
                    }));

            CreateMap<Member , UpdateViewModel>()
                    .ForMember(m => m.BuildingNumber , opt => opt.MapFrom(s => s.Address.BuildingNumber))
                    .ForMember(m => m.City , opt => opt.MapFrom(s => s.Address.city))
                    .ForMember(m => m.Street , opt => opt.MapFrom(s => s.Address.street));


            CreateMap<UpdateViewModel, Member>()
                    .ForMember(m => m.Name, opt => opt.Ignore())
                    .AfterMap((s, d) =>
                    {
                        d.Address.BuildingNumber = s.BuildingNumber;
                        d.Address.city = s.City;
                        d.Address.street = s.Street;

                        d.UpdatedAt = DateTime.Now;
                    });

        }

        private void MembershipMapping()
        {
            CreateMap<Memberships, MembershipViewModel>()
                .ForMember(m => m.MemberName, opt => opt.MapFrom(s => s.Member.Name))
                .ForMember(m => m.PlanName, opt => opt.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();

            CreateMap<Plan , PlanSelectListViewModel>();
            
        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(m => m.Gender, opt => opt.MapFrom(s => s.Gender.ToString()))
                .ForMember(m => m.Address, opt => opt.MapFrom(s => s.Address.ToString()))
                .ForMember(m => m.Specialties, opt => opt.MapFrom(s => s.Specialty.ToString()))
                .ForMember(m => m.HireDate, opt => opt.MapFrom(s => s.CreatedAt));

           

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(m => m.Address, opt => opt.MapFrom(s => new Address()
                {
                    BuildingNumber = s.BuildingNumber,
                       city = s.City,
                       street = s.Street
                }));

            //CreateMap<CreateTrainerViewModel, Trainer>()
            //    .ForMember(m => m.Address.city, opt => opt.MapFrom(s => s.City))
            //    .ForMember(m => m.Address.BuildingNumber, opt => opt.MapFrom(s => s.BuildingNumber))
            //    .ForMember(m => m.Address.street, opt => opt.MapFrom(s => s.Street));

            CreateMap<Trainer, TrainerDetailsViewModel>()
               .ForMember(m => m.Gender, opt => opt.MapFrom(s => s.Gender.ToString()))
               .ForMember(m => m.Address, opt => opt.MapFrom(s => s.Address.ToString()))
               .ForMember(m => m.Specialties, opt => opt.MapFrom(s => s.Specialty.ToString()))
               .ForMember(m => m.HireDate, opt => opt.MapFrom(s => s.CreatedAt));


            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(m => m.BuildingNumber, opt => opt.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(m => m.City, opt => opt.MapFrom(s => s.Address.city))
                .ForMember(m => m.Street, opt => opt.MapFrom(s => s.Address.street));


            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(m => m.Name, opt => opt.Ignore())
                .AfterMap((s, d) =>
                {
                    d.Address.city = s.City;
                    d.Address.street = s.Street;
                    d.Address.BuildingNumber = s.BuildingNumber;

                    d.UpdatedAt = DateTime.Now;
                });

        }


    }
}
