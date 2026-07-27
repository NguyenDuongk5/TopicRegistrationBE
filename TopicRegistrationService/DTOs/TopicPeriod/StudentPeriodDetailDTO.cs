using TopicRegistrationService.DTOs.Topic;

namespace TopicRegistrationService.DTOs.TopicPeriod
{
    public class StudentPeriodDetailDTO
    {
        public int PeriodID { get; set; }

        public string PeriodName { get; set; } = "";

        public string? Description { get; set; }

        public string OwnerName { get; set; } = "";

        public int OwnerID { get; set; }

        public string? FacultyName { get; set; }

        public int? FacultyID { get; set; }

        public bool IsPublic { get; set; }

        public bool AllowProposal { get; set; }

        public string Status { get; set; } = "";

        public int CurrentMember { get; set; }

        public int MaxMember { get; set; }

        public int TopicCount { get; set; }

        public bool Joined { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
        public List<StudentTopicDTO> Topics { get; internal set; }
    }
}