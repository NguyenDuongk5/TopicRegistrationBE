namespace TopicRegistrationService.DTOs.Attachment
{
    public class StudentFeedbackDTO
    {
        public int FeedbackID { get; set; }

        public string Lecturer { get; set; } = "";

        public string Comment { get; set; } = "";

        public DateTime CreatedAt { get; set; }
    }
}