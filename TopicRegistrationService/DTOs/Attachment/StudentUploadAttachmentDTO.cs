namespace TopicRegistrationService.DTOs.Attachment
{
    public class StudentUploadAttachmentDTO
    {
        public int GroupID { get; set; }

        public int UploaderID { get; set; }

        public string FileName { get; set; } = "";

        public string FilePath { get; set; } = "";

        public string FileType { get; set; } = "";

        public long FileSize { get; set; }

        public string Description { get; set; } = "";
    }
}
