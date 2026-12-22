using AutoMapper;
using MVCdemo1.Entities;
using MVCdemo1.ViewModels.Member;

namespace MVCdemo1.Profiles
{
    public class MappingProfile :Profile //this class built-in in the mapping package
    {
        public MappingProfile()
        {
            MemberMapping();
        }
        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString())); //D means gender from ViewModel , S means gender from Entity
        }

    }
}
