using MVC_Demo_S04.Entites;
using MVC_Demo_S04.Repositories.Interfaces;
using MVC_Demo_S04.Services.Interfaces;
using MVC_Demo_S04.ViewModels.Members;

namespace MVC_Demo_S04.Services.Classes
{
    public class MemberService : IMemberService
    {

        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-18));
            if (!isOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;

            var member = _mapper.Map<Member>(model);

            var result = await _memberRepository.AddAsync(member, ct);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            var membersViewModels = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });

            return membersViewModels;
        }

        public Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
            if (member is null)
                return null;

            var membership = member.MemberSubscriptions.FirstOrDefault();
            var viewModel = new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
                PlanName = membership?.Plan.Name,
                MembershipStartDate = membership?.StartDate.ToShortDateString(),
                MembershipEndDate = membership?.EndDate.ToShortDateString(),
                MembershipStatus = membership is null ? null :
                    membership?.StartDate <= now ? "Active" : "Upcoming"
            };
        }
    }
}
