using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TopicRegistrationRepo.Entity
{
    public class Attachment
    {
        [Key]
        public int FileID { get; set; }
        public int GroupID { get; set; }
        public TopicGroup Group { get; set; }
        public int UploaderID { get; set; }
        public User Uploader { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public string Description { get; set; }
        public DateTime UploadDate { get; set; }
        public DateTime? UpdatedAt { get; set; }
        [NotMapped]
        public string? TopicTitle { get; set; }
        [NotMapped]
        public string? GroupName { get; set; }

        [NotMapped]
        public string? UploaderName { get; set; }

    }
}
