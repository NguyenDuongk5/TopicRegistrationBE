namespace TopicRegistrationService.DTOs.Topic
{
    public class UpdateTopicDTO
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int MaxGroup { get; set; }
    }
}
