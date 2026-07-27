namespace TopicRegistrationService.DTOs.Period
{
    public class PeriodListDTO
    {
        public int PeriodID { get; set; }

        public string PeriodName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Owner { get; set; } = string.Empty;

        public string? FacultyName { get; set; }
        public int? FacultyID { get; set; }
        public bool IsPublic { get; set; }

        public bool AllowProposal { get; set; }

        public int CurrentMember { get; set; }

        public int MaxMember { get; set; }

        public int TopicCount { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public bool IsOwner { get; set; }

        public bool IsJoined { get; set; }
    }
}