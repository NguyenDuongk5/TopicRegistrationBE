using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopicRegistrationService.DTOs.Attachment
{
    public class AttachmentDTO
    {
        public int FileID { get; set; }

        public int TopicID { get; set; }

        public string FileName { get; set; }

        public string Uploader { get; set; }

        public string FileType { get; set; }

        public long FileSize { get; set; }

        public DateTime UploadDate { get; set; }
    }
}