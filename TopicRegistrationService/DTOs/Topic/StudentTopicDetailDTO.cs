namespace TopicRegistrationService.DTOs.Topic
{
    public class StudentTopicDetailDTO
    {
        public int TopicID { get; set; }

        public int PeriodID { get; set; }

        public int CreatorID { get; set; }

        public int? SupervisorID { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string Status { get; set; } = "";

        public int MaxMember { get; set; }

        public int CurrentMember { get; set; }

        public string CreatorName { get; set; } = "";

        public string? SupervisorName { get; set; }

        public bool IsLeader { get; set; }

        public bool Joined { get; set; }

        public bool CanEdit { get; set; }

        public bool CanDelete { get; set; }

        public bool CanJoin { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ReviewDate { get; set; }
    }
}