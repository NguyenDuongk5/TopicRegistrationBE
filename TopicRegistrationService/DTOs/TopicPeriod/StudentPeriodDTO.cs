namespace TopicRegistrationService.DTOs.TopicPeriod
{
    public class StudentPeriodDTO
    {
        public int PeriodID { get; set; }

        public string PeriodName { get; set; } = "";

        public string? Description { get; set; }

        public string OwnerName { get; set; } = "";

        public string? FacultyName { get; set; }

        public bool IsPublic { get; set; }

        public int CurrentMember { get; set; }

        public int MaxMember { get; set; }

        public int TopicCount { get; set; }

        public string Status { get; set; } = "";

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool AllowProposal { get; set; }
        public bool IsJoined { get; set; }

        public bool Joined { get; set; }
        public bool CanJoin { get; set; }
    }
}
