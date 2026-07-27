namespace TopicRegistrationService.DTOs.Topic
{
    public class CreateTopicDTO
    {
        public int PeriodID { get; set; }

        public int CreatorID { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Giữ lại để tương thích với client cũ; sức chứa thật nằm ở từng Group.
        public int MaxMember { get; set; }
        public int MaxGroup { get; set; } = 1;
        public string CreatorRole { get; set; } // Lecturer or Student
    }
}
