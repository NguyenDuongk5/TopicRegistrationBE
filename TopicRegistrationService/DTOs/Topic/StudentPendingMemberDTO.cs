namespace TopicRegistrationService.DTOs.Topic
{
    public class StudentPendingMemberDTO
    {
        public int TopicMemberID { get; set; }

        public int UserID { get; set; }

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Avatar { get; set; } = "";

        public DateTime JoinDate { get; set; }
    }
}