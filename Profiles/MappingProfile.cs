using AutoMapper;
using GymProject.Entites;
using GymProject.ViewModels.Member;

namespace GymProject.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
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
    }
}
