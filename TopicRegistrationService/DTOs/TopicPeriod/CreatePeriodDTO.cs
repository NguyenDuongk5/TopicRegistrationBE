namespace TopicRegistrationService.DTOs.TopicPeriod
{
    public class CreatePeriodDTO
    {
        public int? FacultyID { get; set; }
        public bool IsPublic { get; set; }
        public string PeriodName { get; set; }
        public string Description { get; set; }
        public int MaxMember { get; set; }
        public int OwnerID { get; set; }
        public bool AllowProposal { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
