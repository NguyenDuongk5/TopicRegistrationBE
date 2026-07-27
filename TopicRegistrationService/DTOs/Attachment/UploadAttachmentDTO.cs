using Microsoft.AspNetCore.Http;

namespace TopicRegistrationService.DTOs.Attachment
{
    public class UploadAttachmentDTO
    {
        public int GroupID { get; set; }

        public int UploaderID { get; set; }

        public IFormFile File { get; set; }

        public string? Description { get; set; }
    }
}
