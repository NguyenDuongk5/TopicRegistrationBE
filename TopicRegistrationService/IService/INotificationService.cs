using TopicRegistration.Service.Base;
using TopicRegistrationService.DTOs.Notification;

namespace TopicRegistrationService.IService
{
    public interface INotificationService
    {
        Task<PaginationResult<StudentNotificationDTO>> GetNotifications(
            StudentNotificationSearchDTO search);

        Task ReadNotification(
            int notificationId,
            int userId);

        Task ReadAll(
            int userId);

        Task<int> CountUnread(
            int userId);
        Task CreateNotification(
    int userId,
    string title,
    string content
);
    }
}