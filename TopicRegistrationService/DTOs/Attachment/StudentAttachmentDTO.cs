namespace TopicRegistrationService.DTOs.Attachment
{
    public class StudentAttachmentDTO
    {
        public int FileID { get; set; }

        public string FileName { get; set; } = "";

        public string FileType { get; set; } = "";

        public long FileSize { get; set; }

        public string Uploader { get; set; } = "";

        public DateTime UploadDate { get; set; }

        public bool CanDelete { get; set; }
    }
}