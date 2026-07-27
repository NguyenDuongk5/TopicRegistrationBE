namespace TopicRegistrationService.DTOs.Dashboard
{
    public class RecentPeriodDTO
    {
        public int PeriodID { get; set; }

        public string PeriodName { get; set; }

        public string Creator { get; set; }

        public DateTime StartDate { get; set; }

        public string Status { get; set; }
    }
}