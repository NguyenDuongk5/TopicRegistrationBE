namespace TopicRegistrationService.DTOs.Group
{
    public class TopicGroupDTO
    {
        public int GroupID { get; set; }
        public int TopicID { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int MaxMember { get; set; }
        public int CurrentMember { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<GroupMemberDTO> Members { get; set; } = new();
    }
}
