namespace TopicRegistrationService.DTOs.Topic
{
    public class LecturerTopicDTO
    {
        public int TopicID { get; set; }
        public int PeriodID { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string Status { get; set; } = "";

        public int CurrentMember { get; set; }

        public int MaxMember { get; set; }

        public string CreatorName { get; set; } = "";

        public string SupervisorName { get; set; } = "";

        public string PeriodName { get; set; } = "";

        public string FacultyName { get; set; } = "";

        public DateTime CreatedAt { get; set; }
    }
}