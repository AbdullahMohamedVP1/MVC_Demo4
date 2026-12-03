namespace MVC_Demo_S04.ViewModels.Members
{
    public class MemberDetailsViewModel: MemberViewModel
    {
        public string DataOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
