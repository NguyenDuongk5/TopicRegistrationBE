namespace TopicRegistrationService.DTOs.Attachment
{
    public class CreateFeedbackDTO
    {
        public int FileID { get; set; }

        public int LecturerID { get; set; }

        public string Comment { get; set; }
    }
}