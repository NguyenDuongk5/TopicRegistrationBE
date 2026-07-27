using System;
using System.Threading.Tasks;
using TopicRegistrationAPI.DTOs;
using TopicRegistrationRepo.Entity;
using TopicRegistrationService.DTOs.Admin;
using TopicRegistrationService.DTOs.Faculty;

namespace TopicRegistrationService.IService
{
    public interface IAdminService
    {
        Task<string> CreateUserAsync(User user);
        Task<object> GetSystemStatsAsync();
        Task<PaginationResult<User>> GetUsersAsync(AdminFilterParams filterParams);
        Task<PaginationResult<TopicPeriod>> GetPeriodsAsync(AdminFilterParams filterParams);
        Task<string> ClosePeriodAsync(int periodId);
        Task<string> OpenPeriodAsync(int periodId);
        Task<PaginationResult<object>> GetTopicsAsync(AdminFilterParams filterParams);
        Task<object> GetTopicDetailsAsync(int id); // Hoặc trả về một DTO cụ thể của bạn nếu có
        Task<List<FacultyDTO>> GetFacultiesAsync();
    }
}
