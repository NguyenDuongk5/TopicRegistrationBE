using System.Collections.Generic;
using System.Threading.Tasks;
using TopicRegistrationRepo.Entity;

namespace TopicRegistrationRepo.Repo
{
    public interface IAttachmentRepo
    {
        Task<Attachment> GetByIdAsync(int id);
        Task<int> CreateAsync(Attachment attachment);
        Task UpdateAsync(Attachment attachment);
        Task DeleteAsync(int id);
        Task<Feedback> GetFeedbackByIdAsync(int id);
        Task<int> CreateFeedbackAsync(Feedback feedback);
        Task DeleteFeedbackAsync(int id);
        Task<IEnumerable<Attachment>> GetByLecturerIdAsync(int lecturerId);
        Task<IEnumerable<Feedback>> GetFeedbacksByFileIdAsync(int fileId);
        Task<IEnumerable<Attachment>> GetByTopicIdAsync(int topicId);
        Task<IEnumerable<Attachment>> GetByGroupIdAsync(int groupId);
    }
}
