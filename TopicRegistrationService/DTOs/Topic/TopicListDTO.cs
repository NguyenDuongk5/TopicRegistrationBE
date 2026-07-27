namespace TopicRegistrationService.DTOs.Topic
{
    public class TopicListDTO
    {
        public int TopicID { get; set; }
        public int PeriodID { get; set; }   // Thêm dòng này

        public bool CanApprove { get; set; }
        public string Title { get; set; } = string.Empty;

        public string Period { get; set; } = string.Empty;
        public int CreatorID { get; set; }   // thêm

        public int CurrentMember { get; set; }

        public int MaxMember { get; set; }

        public string Status { get; set; } = string.Empty;

        public string Creator { get; set; } = string.Empty;

        public string CreatorRole { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}