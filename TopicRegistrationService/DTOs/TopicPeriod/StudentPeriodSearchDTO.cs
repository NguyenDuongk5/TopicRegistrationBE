using TopicRegistration.Service.Base;

namespace TopicRegistrationService.DTOs.TopicPeriod
{
    public class StudentPeriodSearchDTO : BaseSearch
    {
        public string? Search { get; set; }

        public string? Status { get; set; }

        public int? FacultyId { get; set; }

        public bool? IsPublic { get; set; }
    }
}