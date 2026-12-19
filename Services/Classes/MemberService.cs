using AutoMapper;
using GymProject.Entites;
using GymProject.Repositories.Classes;
using GymProject.Repositories.Interfaces;
using GymProject.Services.Interfaces;
using GymProject.ViewModels.Member;

namespace GymProject.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> memberRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Memberships> membershipRepo;
        private readonly IAttachmentService attachmentServ;
        private readonly MemberRepository memRepo;

        //Inject AutoMapper To The Container
        public MemberService(IGenericRepository<Member> memberRepo , IMapper mapper , IGenericRepository<Memberships> membershipRepo , IAttachmentService attachmentServ , MemberRepository memRepo)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
            this.attachmentServ = attachmentServ;
            this.memRepo = memRepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var member = await memberRepo.GetAllAsync(ct);

            // Member -> MemberViewModel
            //var MemberVm = member.Select(m => new MemberViewModel()
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //   Gender = m.Gender.ToString()
            //});

            // var member = await memberRepo.GetAllAsync(ct);
            // Use the Result returned form the database (member) in the mapping process to convert it to the MemberViewModel type
            // auto mapping
            var MemberVm = mapper.Map<IEnumerable<MemberViewModel>>(member);

            return MemberVm;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;

            // Member -> MemberViewModel
            var MemberVm = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.street} , {member.Address.city} , {member.Address.BuildingNumber}"
            };
            return MemberVm;
        }


        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            // check Phone Number and Email
            if (await memberRepo.AnyAsync(m => m.Email == createMember.Email))
            {
                return false;
            }

            if (await memberRepo.AnyAsync(m => m.Phone == createMember.Phone))
            {
                return false;
            }

            //Create Member
            // CreateMemberViewModel -> Member
            //upload member photo
            using var stream = createMember.PhotoFile.OpenReadStream();

            // The photo variable only has the photo name
            var photo = await attachmentServ.UploadAsunc(stream , createMember.PhotoFile.FileName , "Members Photo" );

           var member = mapper.Map<Member>(createMember);
            member.Photo = photo;

            var result = await memberRepo.AddAsync(member, ct) > 0;

            if(result == false)
            {
                attachmentServ.Delete(member.Photo , "MembersPhoto");
            }

            return result;
        }

        public async Task<UpdateViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(m => m.Id == id, ct);

            if (member is null) return null;

            // Member -> UpdateViewModel
            var MemberVm = mapper.Map<UpdateViewModel>(member);

            return MemberVm;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateViewModel updateModel, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(m => m.Id == id, ct);

            if (member is null) return false;

            if (await memberRepo.AnyAsync(m => m.Email == updateModel.Email && m.Id != id, ct))
            {
                return false;
            }

            if(await memberRepo.AnyAsync(m => m.Phone == updateModel.Phone && m.Id != id , ct))
            {
                               return false;
            }

            // Update Member
            // UpdateViewModel -> Member
            mapper.Map(updateModel, member);

            // you should make a method that update changes in the repository to make the Update
            return await memberRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(m => m.Id == id, ct);

            if (member is null)
            {
                return false;
            }

            var flag = await membershipRepo.AnyAsync(m => m.Id == id && m.EndDate > DateTime.Now, ct);

            if (flag)
            { 
               return false;

            }

            var result = await memberRepo.DeleteAsync(member, ct) > 0;

            if(result && member.Photo is not null)
            {
                attachmentServ.Delete(member.Photo, "MembersPhoto");
            }

            return result;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await memRepo.GetMemberPhoto(memberId, ct);
        }
    }
}
