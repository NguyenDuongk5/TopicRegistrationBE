namespace TopicRegistrationService.DTOs.TopicPeriod
{
    public class PeriodMemberDTO
    {
        public int UserID { get; set; }

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Role { get; set; } = "";

        public string MemberRole { get; set; } = "";

        public DateTime JoinDate { get; set; }
        public int MemberID { get; set; }
        public string Status { get; set; } = "";
        public DateTime? LeaveDate { get; set; }
    }
}
