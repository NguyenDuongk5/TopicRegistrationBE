using TopicRegistration.Service.Base;

namespace TopicRegistrationService.DTOs.Topic
{
    public class StudentTopicSearchDTO : BaseSearch
    {
        public int PeriodID { get; set; }

        public string? Status { get; set; }

        public bool MyTopic { get; set; }

        public int StudentID { get; set; }
    }
}