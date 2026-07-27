namespace TopicRegistrationService.DTOs.Notification
{
    public class StudentNotificationDTO
    {
        public int NotificationID { get; set; }

        public string Title { get; set; } = "";

        public string Content { get; set; } = "";

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}