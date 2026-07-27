namespace TopicRegistrationService.DTOs.Dashboard
{
    public class StudentDashboardStatisticDTO
    {
        public int JoinedPeriod { get; set; }

        public int JoinedTopic { get; set; }

        public int PendingTopic { get; set; }

        public int UnreadNotification { get; set; }
    }
}