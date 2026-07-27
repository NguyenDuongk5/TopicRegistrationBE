namespace TopicRegistrationService.DTOs.Topic
{
    public class StudentUpdateTopicDTO
    {
        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public int MaxMember { get; set; }
    }
}