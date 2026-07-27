using TopicRegistrationService.DTOs.Dashboard;

namespace TopicRegistrationService.IService
{
    public interface IDashboardService
    {
        Task<DashboardDTO> GetLecturerDashboard(int lecturerId);
        Task<StudentDashboardDTO> GetStudentDashboard(int studentId);
    }
}