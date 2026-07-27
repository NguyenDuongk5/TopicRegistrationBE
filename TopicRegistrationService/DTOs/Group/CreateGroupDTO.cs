namespace TopicRegistrationService.DTOs.Group
{
    public class CreateGroupDTO
    {
        public int TopicID { get; set; }
        public int LeaderID { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public int MaxMember { get; set; }
        public List<int> MemberIDs { get; set; } = new();
    }
}
