namespace TopicRegistrationService.DTOs.Topic
{
    public class TopicMemberDTO
    {
        public int UserID { get; set; }

        public string FullName { get; set; } = "";

        public string Role { get; set; } = "";

        public string Status { get; set; } = "";

        public DateTime JoinDate { get; set; }
        public string Email { get; set; }
    }
}