using AutoMapper;
using MVCdemo1.Reposatories.Interfaces;
using MVCdemo1.Services.Interfaces;
using MVCdemo1.ViewModels.Member;

namespace MVCdemo1.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberReposatory memberRepo;
        private readonly IMapper mapper;

        //inject member reposatory from the container 
        //inject automapper from the container
        public MemberService(IMemberReposatory memberRepo , IMapper mapper)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id , ct);
            if (member is null) return null;
            //member -> memberdetailsviewmodel
            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DOB.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country} "

            };
            return memberVM;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Members = await memberRepo.GetAllAsync(ct);
            // auto mapping
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(Members);

            return memberVM;
        }
    }
}
