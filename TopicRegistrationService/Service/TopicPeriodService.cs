using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopicRegistrationRepo.Entity;
using TopicRegistrationRepo.Repo;
using TopicRegistrationService.DTOs.Topic;
using TopicRegistrationService.DTOs.TopicPeriod;
using TopicRegistrationService.IService;

namespace TopicRegistrationService.Service
{
    public class TopicPeriodService : ITopicPeriodService
    {
        private readonly ITopicPeriodRepo _periodRepo;
        private readonly IGroupRepo _groupRepo;
        private readonly INotificationService _notificationService;

        public TopicPeriodService(
            ITopicPeriodRepo periodRepo,
            IGroupRepo groupRepo,
            INotificationService notificationService)
        {
            _periodRepo = periodRepo;
            _groupRepo = groupRepo;
            _notificationService = notificationService;
        }

        public async Task<int> CreatePeriod(CreatePeriodDTO dto)
        {
            var period = new TopicPeriod
            {
                FacultyID = dto.FacultyID,
                IsPublic = dto.IsPublic,
                PeriodName = dto.PeriodName,
                Description = dto.Description,
                MaxMember = dto.MaxMember,
                OwnerID = dto.OwnerID,
                AllowProposal = dto.AllowProposal,
                Status = "Draft",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate
            };

            if (period.StartDate >= period.EndDate)
                throw new Exception("Ngày kết thúc phải sau ngày bắt đầu");

            return await _periodRepo.CreateAsync(period);
        }

        public async Task UpdatePeriod(int id, CreatePeriodDTO dto)
        {
            var period = await _periodRepo.GetByIdAsync(id);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại");
            if (period.OwnerID != dto.OwnerID)
                throw new Exception("Chỉ Owner được sửa đợt đăng ký.");
            if (period.Status == "Closed" || period.EndDate <= DateTime.Now)
                throw new Exception("Đợt đăng ký đã đóng, chỉ có thể xem dữ liệu.");
            if (dto.StartDate >= dto.EndDate)
                throw new Exception("Ngày kết thúc phải sau ngày bắt đầu");

            period.FacultyID = dto.FacultyID;
            period.IsPublic = dto.IsPublic;
            period.PeriodName = dto.PeriodName;
            period.Description = dto.Description;
            period.MaxMember = dto.MaxMember;
            period.AllowProposal = dto.AllowProposal;
            period.StartDate = dto.StartDate;
            period.EndDate = dto.EndDate;

            await _periodRepo.UpdateAsync(period);
            await NotifyPeriodMembers(
                period,
                "Đợt đăng ký được cập nhật",
                $"Thông tin đợt đăng ký \"{period.PeriodName}\" vừa được cập nhật.");
        }

        public async Task DeletePeriod(int id, int ownerId)
        {
            var period = await _periodRepo.GetByIdAsync(id);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại");
            if (period.OwnerID != ownerId || period.Status != "Draft")
                throw new Exception("Chỉ Owner được xóa đợt đăng ký khi chưa công khai.");

            await _periodRepo.DeleteAsync(id);
        }

        public async Task LockPeriod(int id)
        {
            var period = await _periodRepo.GetByIdAsync(id);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại");

            period.Status = "Locked";
            await _periodRepo.UpdateAsync(period);
            await NotifyPeriodMembers(
                period,
                "Đợt đăng ký đã khóa",
                $"Đợt đăng ký \"{period.PeriodName}\" đã bị khóa.");
        }

        public async Task UnlockPeriod(int id)
        {
            var period = await _periodRepo.GetByIdAsync(id);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại");

            period.Status = "Open";
            await _periodRepo.UpdateAsync(period);
            await NotifyPeriodMembers(
                period,
                "Đợt đăng ký đã mở",
                $"Đợt đăng ký \"{period.PeriodName}\" đã được mở lại.");
        }

        public async Task<bool> ToggleAllowProposals(int id)
        {
            var period = await _periodRepo.GetByIdAsync(id);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại");

            period.AllowProposal = !period.AllowProposal;
            await _periodRepo.UpdateAsync(period);
            await NotifyPeriodMembers(
                period,
                period.AllowProposal ? "Đã mở đề xuất đề tài" : "Đã đóng đề xuất đề tài",
                period.AllowProposal
                    ? $"Đợt \"{period.PeriodName}\" hiện cho phép đề xuất đề tài."
                    : $"Đợt \"{period.PeriodName}\" đã ngừng nhận đề xuất đề tài.");
            return period.AllowProposal;
        }

        public async Task<object> GetStudentPeriods(int studentId, StudentPeriodSearchDTO search)
        {
            var periods = await _periodRepo.GetStudentPeriodsAsync(studentId);

            var now = DateTime.Now;
            return periods.Select(p => new StudentPeriodDTO
            {
                PeriodID = p.PeriodID,
                PeriodName = p.PeriodName,
                Description = p.Description,
                FacultyName = p.Faculty?.FacultyName,
                IsPublic = p.IsPublic,
                CurrentMember = p.PeriodMembers?.Count(pm => pm.Status == "Joined") ?? 0,
                MaxMember = p.MaxMember,
                TopicCount = p.Topics?.Count ?? 0,
                Status = p.Status,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                AllowProposal = p.AllowProposal,
                IsJoined = p.PeriodMembers?.Any(pm => pm.UserID == studentId && pm.Status == "Joined") ?? false,
                Joined = p.PeriodMembers?.Any(pm => pm.UserID == studentId && pm.Status == "Joined") ?? false,
                CanJoin = p.Status == "Open" && 
                         (p.PeriodMembers?.Count(pm => pm.Status == "Joined") ?? 0) < p.MaxMember &&
                         now >= p.StartDate && now <= p.EndDate &&
                         !(p.PeriodMembers?.Any(pm => pm.UserID == studentId && pm.Status == "Joined") ?? false)
            }).ToList();
        }

        public async Task<object> GetPeriodDetail(int periodId, int studentId)
        {
            var period = await _periodRepo.GetByIdWithMembersAsync(periodId);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại");
            if (period.Status == "Draft" && period.OwnerID != studentId)
                throw new Exception("Đợt đăng ký chưa được công khai.");

            var groupCounts = new Dictionary<int, int>();
            foreach (var topic in period.Topics ?? new List<Topic>())
            {
                var groups = await _groupRepo.GetByTopicIdAsync(topic.TopicID);
                groupCounts[topic.TopicID] = groups.Count;
            }

            return new StudentPeriodDetailDTO
            {
                PeriodID = period.PeriodID,
                PeriodName = period.PeriodName,
                Description = period.Description,

                OwnerID = period.OwnerID,
                OwnerName = period.OwnerName,

                FacultyID = period.FacultyID,
                FacultyName = period.Faculty?.FacultyName,

                IsPublic = period.IsPublic,
                Status = period.Status,

                StartDate = period.StartDate,
                EndDate = period.EndDate,

                CurrentMember = period.PeriodMembers?.Count(pm => pm.Status == "Joined") ?? 0,
                MaxMember = period.MaxMember,

                TopicCount = period.Topics?.Count ?? 0,

                AllowProposal = period.AllowProposal,

                Topics = period.Topics?.Select(t =>
                {
                    var currentMember =
                        t.TopicMembers?.Count(tm => tm.Status == "Approved") ?? 0;


                    var joined =
                        t.TopicMembers?.Any(tm =>
                            tm.UserID == studentId &&
                            tm.Status == "Approved"
                        ) ?? false;


                    return new StudentTopicDTO
                    {
                        TopicID = t.TopicID,
                        CreatorID = t.CreatorID,

                        Title = t.Title,

                        Description = t.Description,

                        Status = t.Status,


                        CurrentMember = currentMember,

                        MaxMember = t.MaxMember,
                        MaxGroup = t.MaxGroup,
                        GroupCount = groupCounts.GetValueOrDefault(t.TopicID),


                        Joined = joined,


                        CanJoin =
                            t.Status == "InProgress"
                            &&
                            currentMember < t.MaxMember
                            &&
                            !joined,


                        CreatorName = t.CreatorName,

                        SupervisorName = t.SupervisorName,


                        CreatedAt = t.CreatedAt
                    };

                }).ToList() ?? new List<StudentTopicDTO>(),
                Joined = period.PeriodMembers?.Any(pm => pm.UserID == studentId && pm.Status == "Joined") ?? false
            };
        }

        public async Task<object> JoinPeriod(int periodId, int studentId)
        {
            var period = await _periodRepo.GetByIdWithMembersAsync(periodId);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại");

            // Kiểm tra đợt đăng ký còn mở
            if (period.Status != "Open")
                throw new Exception("Đợt đăng ký đã đóng");

            // Kiểm tra thời gian đăng ký
            if (DateTime.Now < period.StartDate || DateTime.Now > period.EndDate)
                throw new Exception("Không trong thời gian đăng ký");

            // Kiểm tra đã tham gia chưa
            if (period.PeriodMembers?.Any(pm => pm.UserID == studentId && pm.Status == "Joined") ?? false)
                throw new Exception("Bạn đã tham gia đợt đăng ký này");

            // Kiểm tra số lượng thành viên
            var currentMembers = period.PeriodMembers?.Count(pm => pm.Status == "Joined") ?? 0;
            if (currentMembers >= period.MaxMember)
                throw new Exception("Đợt đăng ký đã đủ thành viên");

            // Kiểm tra khoa (nếu không phải public)
            if (!period.IsPublic)
            {
                var userFaculty = await _periodRepo.GetUserFacultyAsync(studentId);
                if (userFaculty != period.FacultyID)
                    throw new Exception("Bạn không thuộc khoa được phép tham gia");
            }

            // Thêm thành viên
            var member = new PeriodMember
            {
                PeriodID = periodId,
                UserID = studentId,
                MemberRole = "Student",
                Status = "Joined",
                JoinDate = DateTime.Now
            };

            await _periodRepo.AddMemberAsync(member);
            await _notificationService.CreateNotification(
                studentId,
                "Tham gia đợt đăng ký",
                $"Bạn đã tham gia đợt đăng ký \"{period.PeriodName}\" thành công."
            );

            // Thông báo cho chủ đợt đăng ký
            await _notificationService.CreateNotification(
                period.OwnerID,
                "Có thành viên mới",
                $"Có sinh viên vừa tham gia đợt đăng ký \"{period.PeriodName}\"."
            );
            return new { success = true, message = "Tham gia đợt đăng ký thành công" };
        }

        public async Task<object> LeavePeriod(int periodId, int studentId)
        {
            var period = await _periodRepo.GetByIdWithMembersAsync(periodId);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại");

            // Kiểm tra đã tham gia chưa
            var member = period.PeriodMembers?.FirstOrDefault(pm => pm.UserID == studentId && pm.Status == "Joined");
            if (member == null)
                throw new Exception("Bạn chưa tham gia đợt đăng ký này");

            // Kiểm tra có đang tham gia đề tài nào không
            if (period.Topics?.Any(t => 
                t.TopicMembers?.Any(tm => tm.UserID == studentId && tm.Status == "Approved") ?? false) ?? false)
            {
                throw new Exception("Không thể rời đợt đăng ký khi đang tham gia đề tài");
            }

            // Cập nhật trạng thái thành Left
            member.Status = "Left";
            member.LeaveDate = DateTime.Now;
            await _periodRepo.UpdateMemberAsync(member);
            await _notificationService.CreateNotification(
                studentId,
                "Rời đợt đăng ký",
                $"Bạn đã rời đợt đăng ký \"{period.PeriodName}\"."
            );

            // Thông báo cho chủ đợt đăng ký
            await _notificationService.CreateNotification(
                period.OwnerID,
                "Thành viên rời đợt đăng ký",
                $"Có sinh viên vừa rời khỏi đợt đăng ký \"{period.PeriodName}\"."
            );
            return new { success = true, message = "Rời đợt đăng ký thành công" };
        }

        public async Task<object> GetPeriodMembers(int periodId, string keyword)
        {
            var members = await _periodRepo.GetPeriodMembersAsync(periodId, keyword);

            return members.Select(m => new PeriodMemberDTO
            {
                MemberID = m.MemberID,
                UserID = m.UserID,
                FullName = m.User?.FullName,
                Email = m.User?.Email,
                MemberRole = m.MemberRole,
                Status = m.Status,
                JoinDate = m.JoinDate,
                LeaveDate = m.LeaveDate
            }).ToList();
        }

        private async Task NotifyPeriodMembers(
            TopicPeriod period,
            string title,
            string content)
        {
            var detail = await _periodRepo.GetByIdWithMembersAsync(period.PeriodID);
            var recipients = (detail?.PeriodMembers ?? new List<PeriodMember>())
                .Where(member => member.Status == "Joined")
                .Select(member => member.UserID)
                .Append(period.OwnerID)
                .Distinct();

            foreach (var userId in recipients)
                await _notificationService.CreateNotification(userId, title, content);
        }
    }
}
