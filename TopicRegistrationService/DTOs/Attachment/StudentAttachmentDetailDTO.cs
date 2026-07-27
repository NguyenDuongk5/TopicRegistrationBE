namespace TopicRegistrationService.DTOs.Attachment
{
    public class StudentAttachmentDetailDTO
    {
        public int FileID { get; set; }

        public int TopicID { get; set; }

        public string FileName { get; set; } = "";

        public string FileType { get; set; } = "";

        public long FileSize { get; set; }

        public string Description { get; set; } = "";

        public string FilePath { get; set; } = "";

        public string Uploader { get; set; } = "";

        public DateTime UploadDate { get; set; }

        public bool CanDelete { get; set; }

        public List<StudentFeedbackDTO> Feedbacks { get; set; }
            = new();
    }
}