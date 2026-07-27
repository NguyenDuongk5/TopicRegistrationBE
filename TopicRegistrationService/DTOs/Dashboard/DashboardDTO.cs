namespace TopicRegistrationService.DTOs.Dashboard
{
    public class DashboardDTO
    {
        public DashboardStatisticDTO Statistic { get; set; } = new();

        public List<RecentPeriodDTO> RecentPeriods { get; set; } = new();

        public List<PendingTopicDTO> PendingTopics { get; set; } = new();
    }
}