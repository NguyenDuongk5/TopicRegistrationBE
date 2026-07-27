namespace TopicRegistrationService.DTOs.Dashboard
{
    public class LecturerDashboardDTO
    {
        public DashboardStatisticDTO Statistic { get; set; }

        public List<RecentPeriodDTO> RecentPeriods { get; set; }

        public List<PendingTopicDTO> PendingTopics { get; set; }
    }
}