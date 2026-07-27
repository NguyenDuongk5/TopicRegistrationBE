namespace TopicRegistrationService.DTOs.Topic
{
    public class StudentTopicMemberDTO
    {
        public int TopicMemberID { get; set; }

        public int UserID { get; set; }

        public string FullName { get; set; } = "";

        public string Avatar { get; set; } = "";

        public string Role { get; set; } = "";

        public DateTime JoinDate { get; set; }
    }
}