using MVC_Demo_S04.ViewModels.Members;

namespace MVC_Demo_S04.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct=default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

    }
}
