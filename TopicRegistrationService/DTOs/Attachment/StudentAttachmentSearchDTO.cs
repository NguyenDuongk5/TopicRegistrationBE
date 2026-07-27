using TopicRegistration.Service.Base;

namespace TopicRegistrationService.DTOs.Attachment
{
    public class StudentAttachmentSearchDTO : BaseSearch
    {
        public int TopicID { get; set; }

        public int StudentID { get; set; }
    }
}