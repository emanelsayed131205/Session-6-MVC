using MVCdemo1.ViewModels.Member;

namespace MVCdemo1.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id , CancellationToken ct = default);
    }
}
