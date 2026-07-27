using System.Threading.Tasks;
using TopicRegistrationService.DTOs.Attachment;

namespace TopicRegistrationService.IService
{
    public interface IAttachmentService
    {
        Task<object> GetAttachments(StudentAttachmentSearchDTO search);
        Task<object> GetAttachmentDetail(int fileId, int studentId);
        Task<int> UploadAttachment(StudentUploadAttachmentDTO dto);
        Task<object> GetByTopic(int topicId);
        Task<object> GetByGroup(int groupId, int studentId);
        Task DeleteAttachment(int fileId, int studentId);
        Task Upload(UploadAttachmentDTO dto);
        Task Delete(int id);
        Task<object> GetFeedbacks(int fileId);
        Task<int> CreateFeedback(StudentCreateFeedbackDTO dto);
        Task DeleteFeedback(int feedbackId, int lecturerId);
        Task<object> GetLecturerAttachments(int lecturerId);
    }
}
