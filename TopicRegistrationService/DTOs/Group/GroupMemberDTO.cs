namespace TopicRegistrationService.DTOs.Group
{
    public class GroupMemberDTO
    {
        public int GroupMemberID { get; set; }
        public int UserID { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; }
    }
}
