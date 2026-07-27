using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TopicRegistrationRepo.Entity;
using TopicRegistrationRepo.Repo;
using TopicRegistrationService.DTOs.Attachment;
using TopicRegistrationService.IService;

namespace TopicRegistrationService.Service
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IAttachmentRepo _attachmentRepo;
        private readonly IGroupRepo _groupRepo;
        private readonly INotificationService _notificationService;
        public AttachmentService(
    IAttachmentRepo attachmentRepo,
    IGroupRepo groupRepo,
    INotificationService notificationService)
        {
            _attachmentRepo = attachmentRepo;
            _groupRepo = groupRepo;
            _notificationService = notificationService;
        }
        public async Task<object> GetLecturerAttachments(int lecturerId)
        {
            var attachments = await _attachmentRepo.GetByLecturerIdAsync(lecturerId);

            return attachments.Select(a => new
            {
                a.FileID,
                a.FileName,
                a.FileType,
                a.UploadDate,
                a.UpdatedAt,
                a.TopicTitle,
                a.GroupName,
                a.UploaderName
            });
        }

        // Implement other interface methods here
        public Task<object> GetAttachments(StudentAttachmentSearchDTO search) => throw new NotImplementedException();
        public Task<object> GetAttachmentDetail(int fileId, int studentId) => throw new NotImplementedException();
        public async Task<int> UploadAttachment(StudentUploadAttachmentDTO dto)
        {
            var attachment = new Attachment
            {
                GroupID = dto.GroupID,
                UploaderID = dto.UploaderID,
                FileName = dto.FileName,
                FilePath = $"uploads/{Guid.NewGuid()}{Path.GetExtension(dto.FileName)}",
                FileType = Path.GetExtension(dto.FileName),
                FileSize = dto.FileSize,
                Description = dto.Description,
                UploadDate = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // Save file to storage would be implemented here
            return await _attachmentRepo.CreateAsync(attachment);
        }

        public async Task<object> GetByGroup(int groupId, int studentId)
        {
            var members = await _groupRepo.GetMembersAsync(groupId, "Approved");
            if (!members.Any(x => x.UserID == studentId))
                throw new Exception("Bạn không thuộc nhóm này.");

            var attachments = await _attachmentRepo.GetByGroupIdAsync(groupId);
            return attachments.Select(a => new StudentAttachmentDTO
            {
                FileID = a.FileID,
                FileName = a.FileName,
                FileType = a.FileType,
                FileSize = a.FileSize,
                UploadDate = a.UploadDate,
                Uploader = a.UploaderName ?? "",
                CanDelete = a.UploaderID == studentId
            });
        }

        public async Task<object> GetByTopic(int topicId)
        {
            var attachments =
                await _attachmentRepo.GetByTopicIdAsync(topicId);


            return attachments.Select(a => new StudentAttachmentDTO
            {
                FileID = a.FileID,
                FileName = a.FileName,
                FileType = a.FileType,
                FileSize = a.FileSize,
                UploadDate = a.UploadDate,
                //Uploader = a.Uploader?.FullName ?? "",
                Uploader = a.UploaderName ?? "",
                CanDelete = false
            });
        }

        public async Task DeleteAttachment(int fileId, int studentId)
        {
            var attachment = await _attachmentRepo.GetByIdAsync(fileId);
            if (attachment == null || attachment.UploaderID != studentId)
                throw new Exception("Không tìm thấy tài liệu hoặc không có quyền xóa");

            // Delete file from storage would be implemented here
            await _attachmentRepo.DeleteAsync(fileId);
        }

        public async Task Upload(UploadAttachmentDTO dto)
        {
            var attachment = new Attachment
            {
                GroupID = dto.GroupID,
                UploaderID = dto.UploaderID,
                FileName = dto.File.FileName,
                FilePath = $"uploads/{Guid.NewGuid()}{Path.GetExtension(dto.File.FileName)}",
                FileType = Path.GetExtension(dto.File.FileName),
                FileSize = dto.File.Length,
                Description = dto.Description,
                UploadDate = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // Save file to storage would be implemented here
            await _attachmentRepo.CreateAsync(attachment);
        }

        public async Task Delete(int id)
        {
            var attachment = await _attachmentRepo.GetByIdAsync(id);
            if (attachment == null)
                throw new Exception("Không tìm thấy tài liệu");

            // Delete file from storage would be implemented here
            await _attachmentRepo.DeleteAsync(id);
        }
        public async Task<object> GetFeedbacks(int fileId)
        {
            var feedbacks = await _attachmentRepo.GetFeedbacksByFileIdAsync(fileId);
            return feedbacks.Select(f => new {
                f.FeedbackID,
                f.Comment,
                f.CreatedAt,
                LecturerName = f.Lecturer?.FullName
            });
        }

        public async Task<int> CreateFeedback(StudentCreateFeedbackDTO dto)
        {
            var feedback = new Feedback
            {
                FileID = dto.FileID,
                LecturerID = dto.LecturerID,
                Comment = dto.Comment,
                CreatedAt = DateTime.Now
            };

            var id = await _attachmentRepo.CreateFeedbackAsync(feedback);

            var attachment = await _attachmentRepo.GetByIdAsync(dto.FileID);

            if (attachment != null)
            {
                await _notificationService.CreateNotification(
                    attachment.UploaderID,
                    "Nhận xét tài liệu",
                    $"Giảng viên đã nhận xét tài liệu \"{attachment.FileName}\" của bạn."
                );
            }

            return id;
        }
        public async Task DeleteFeedback(int feedbackId, int lecturerId)
        {
            var feedback = await _attachmentRepo.GetFeedbackByIdAsync(feedbackId);
            if (feedback == null || feedback.LecturerID != lecturerId)
                throw new Exception("Không tìm thấy phản hồi hoặc không có quyền xóa");

            await _attachmentRepo.DeleteFeedbackAsync(feedbackId);
        }
    }
}
