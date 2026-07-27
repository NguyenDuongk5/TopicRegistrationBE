using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TopicRegistrationRepo.Data;
using TopicRegistrationRepo.Entity;
using TopicRegistrationService.DTOs.Topic;
using TopicRegistrationService.IService;

namespace TopicRegistrationService.Service
{
    public class MemberService : IMemberService
    {
        private readonly ApplicationDbContext _context;

        private readonly INotificationService _notificationService;

        public MemberService(
            ApplicationDbContext context,
            INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // Sinh viên gửi yêu cầu xin tham gia đề tài
        public async Task<string> RequestToJoinTopicAsync(int studentId, JoinRequestDTO dto)
        {
            var topic = await _context.Topics.FindAsync(dto.TopicID);
            if (topic == null) return "Đề tài không tồn tại.";
            if (topic.Status != "InProgress") return "Đề tài này hiện không ở trạng thái tuyển thành viên.";

            // Một sinh viên chỉ thuộc/chờ duyệt một đề tài trong cùng đợt đăng ký.
            var hasGroup = await _context.TopicMembers
                .AnyAsync(m =>
                    m.UserID == studentId &&
                    m.Topic.PeriodID == topic.PeriodID &&
                    (m.Status == "Pending" || m.Status == "Approved"));
            if (hasGroup) return "Bạn đã thuộc hoặc đang xin tham gia một đề tài khác trong đợt này.";

            // Tạo yêu cầu chờ duyệt
            var newRequest = new TopicMember
            {
                TopicID = dto.TopicID,
                UserID = studentId,
                Role = "Member",
                Status = "Pending" // Chờ trưởng nhóm duyệt
            };

            _context.TopicMembers.Add(newRequest);
            await _context.SaveChangesAsync();
            var leader = await _context.TopicMembers
                .Where(x =>
                    x.TopicID == dto.TopicID &&
                    x.Role == "Leader" &&
                    x.Status == "Approved")
                .Select(x => x.UserID)
                .FirstOrDefaultAsync();

            if (leader > 0)
            {
                await _notificationService.CreateNotification(
                    leader,
                    "Có yêu cầu tham gia",
                    $"Có sinh viên vừa gửi yêu cầu tham gia đề tài \"{topic.Title}\"."
                );
            }
            return "Thành công";
        }

        // Trưởng nhóm duyệt hoặc từ chối thành viên mới
        public async Task<string> ApproveMemberAsync(int leaderId, int topicMemberId, string action)
        {
            var request = await _context.TopicMembers.FindAsync(topicMemberId);
            if (request == null) return "Yêu cầu thành viên không tồn tại.";

            // Xác thực: Người duyệt phải là Trưởng nhóm (Leader) của đề tài đó
            var isLeader = await _context.TopicMembers
                .AnyAsync(m => m.TopicID == request.TopicID && m.UserID == leaderId && m.Role == "Leader" && m.Status == "Approved");
            if (!isLeader) return "Bạn không có quyền duyệt thành viên cho nhóm này.";

            if (action == "Approve")
            {
                request.Status = "Approved";
                request.ApprovedDate = DateTime.Now;
            }
            else if (action == "Reject")
            {
                request.Status = "Rejected";
            }

            await _context.SaveChangesAsync();

            if (action == "Approve")
            {
                var topic = await _context.Topics.FindAsync(request.TopicID);

                await _notificationService.CreateNotification(
                    request.UserID,
                    "Yêu cầu đã được chấp nhận",
                    $"Bạn đã được chấp nhận tham gia đề tài \"{topic.Title}\"."
                );
            }
            else if (action == "Reject")
            {
                var topic = await _context.Topics.FindAsync(request.TopicID);

                await _notificationService.CreateNotification(
                    request.UserID,
                    "Yêu cầu bị từ chối",
                    $"Yêu cầu tham gia đề tài \"{topic.Title}\" đã bị từ chối."
                );
            }
            return "Thành công";
        }
    }
}
