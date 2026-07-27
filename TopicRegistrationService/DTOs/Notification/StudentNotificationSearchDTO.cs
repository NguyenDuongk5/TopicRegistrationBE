using TopicRegistration.Service.Base;

namespace TopicRegistrationService.DTOs.Notification
{
    public class StudentNotificationSearchDTO : BaseSearch
    {
        public int UserID { get; set; }

        public bool? IsRead { get; set; }
    }
}