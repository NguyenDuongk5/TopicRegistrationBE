using TopicRegistrationService.DTOs.Notification;
using TopicRegistrationService.DTOs.Topic;
using TopicRegistrationService.DTOs.TopicPeriod;

namespace TopicRegistrationService.DTOs.Dashboard
{
    public class StudentDashboardDTO
    {
        public StudentDashboardStatisticDTO Statistic { get; set; }

        public List<StudentPeriodDTO> RecentPeriods { get; set; } = new();

        public List<StudentTopicDTO> MyTopics { get; set; } = new();

        public List<StudentNotificationDTO> Notifications { get; set; } = new();
    }
}