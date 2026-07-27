using TopicRegistrationRepo.Entity;
using TopicRegistrationRepo.Repo;
using TopicRegistrationService.DTOs.Group;
using TopicRegistrationService.IService;

namespace TopicRegistrationService.Service
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepo _groupRepo;
        private readonly ITopicRepo _topicRepo;
        private readonly ITopicPeriodRepo _periodRepo;
        private readonly INotificationService _notificationService;

        public GroupService(
            IGroupRepo groupRepo,
            ITopicRepo topicRepo,
            ITopicPeriodRepo periodRepo,
            INotificationService notificationService)
        {
            _groupRepo = groupRepo;
            _topicRepo = topicRepo;
            _periodRepo = periodRepo;
            _notificationService = notificationService;
        }

        public async Task<int> CreateGroup(CreateGroupDTO dto)
        {
            var topic = await _topicRepo.GetByIdAsync(dto.TopicID);
            if (topic == null)
                throw new Exception("Đề tài không tồn tại.");
            var period = await _periodRepo.GetByIdAsync(topic.PeriodID);
            if (period == null || period.Status != "Open" || period.EndDate <= DateTime.Now)
                throw new Exception("Đợt đăng ký đang bị khóa hoặc đã đóng, không thể tạo nhóm.");
            if (topic.Status != "InProgress")
                throw new Exception("Chỉ được tạo nhóm khi đề tài đang thực hiện.");
            if (dto.MaxMember < 1)
                throw new Exception("Số thành viên tối đa phải lớn hơn 0.");
            var memberIds = dto.MemberIDs
                .Append(dto.LeaderID)
                .Where(id => id > 0)
                .Distinct()
                .ToList();
            if (dto.LeaderID < 1)
                throw new Exception("Phải chọn trưởng nhóm.");
            if (memberIds.Count > dto.MaxMember)
                throw new Exception("Số thành viên được chọn vượt quá giới hạn của nhóm.");
            foreach (var userId in memberIds)
            {
                if (await _groupRepo.GetActiveMembershipAsync(userId, topic.PeriodID) != null)
                    throw new Exception($"Sinh viên ID {userId} đã thuộc hoặc đang xin tham gia một nhóm khác trong đợt này.");
            }

            var existingGroups = await _groupRepo.GetByTopicIdAsync(dto.TopicID);
            if (existingGroups.Count >= topic.MaxGroup)
                throw new Exception($"Đề tài chỉ cho phép tối đa {topic.MaxGroup} nhóm.");

            var group = new TopicGroup
            {
                TopicID = dto.TopicID,
                GroupName = string.IsNullOrWhiteSpace(dto.GroupName)
                    ? $"Nhóm {existingGroups.Count + 1}"
                    : dto.GroupName.Trim(),
                MaxMember = dto.MaxMember,
                Status = "Active",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            var groupId = await _groupRepo.CreateGroupAsync(group);
            foreach (var userId in memberIds)
            {
                await _groupRepo.AddMemberAsync(new GroupMember
                {
                    GroupID = groupId,
                    UserID = userId,
                    Role = userId == dto.LeaderID ? "Leader" : "Member",
                    Status = "Approved",
                    JoinedAt = DateTime.Now,
                    ApprovedAt = DateTime.Now
                });
            }

            foreach (var userId in memberIds)
            {
                await _notificationService.CreateNotification(
                    userId,
                    userId == dto.LeaderID ? "Bạn là trưởng nhóm" : "Bạn đã được thêm vào nhóm",
                    userId == dto.LeaderID
                        ? $"Bạn là trưởng nhóm của \"{group.GroupName}\"."
                        : $"Bạn đã được thêm vào \"{group.GroupName}\".");
            }

            return groupId;
        }

        public async Task<object> GetTopicGroups(int topicId)
        {
            var topic = await _topicRepo.GetByIdAsync(topicId);
            if (topic == null)
                throw new Exception("Đề tài không tồn tại.");

            var groups = await _groupRepo.GetByTopicIdAsync(topicId);
            var result = new List<TopicGroupDTO>();
            foreach (var group in groups)
                result.Add(await MapGroup(group));

            return new
            {
                topic.TopicID,
                topic.Title,
                GroupCount = result.Count,
                Groups = result
            };
        }

        public async Task<object> GetGroupDetail(int groupId)
        {
            var group = await RequireGroup(groupId);
            return await MapGroup(group);
        }

        public async Task<object> GetPendingRequests(int groupId, int leaderId)
        {
            await RequireLeader(groupId, leaderId);
            var requests = await _groupRepo.GetMembersAsync(groupId, "Pending");
            return requests.Select(x => new GroupMemberDTO
            {
                GroupMemberID = x.GroupMemberID,
                UserID = x.UserID,
                FullName = x.User?.FullName,
                Email = x.User?.Email,
                Role = x.Role,
                Status = x.Status,
                JoinedAt = x.JoinedAt
            }).ToList();
        }

        public async Task<object?> GetActiveMembership(int studentId, int periodId)
        {
            var membership = await _groupRepo.GetActiveMembershipAsync(studentId, periodId);
            if (membership == null)
                return null;

            var group = await RequireGroup(membership.GroupID);
            return new
            {
                membership.GroupMemberID,
                membership.GroupID,
                membership.UserID,
                membership.Role,
                membership.Status,
                group.TopicID,
                group.GroupName
            };
        }

        public async Task<int> RequestJoin(int groupId, int studentId)
        {
            var group = await RequireGroup(groupId);
            if (group.Status != "Active")
                throw new Exception("Nhóm đang bị khóa hoặc không nhận thành viên.");
            var topic = await _topicRepo.GetByIdAsync(group.TopicID)
                ?? throw new Exception("Đề tài không tồn tại.");
            var period = await _periodRepo.GetByIdAsync(topic.PeriodID);
            if (period == null || period.Status != "Open" || period.EndDate <= DateTime.Now)
                throw new Exception("Registration period is locked or expired. Cannot join this group.");
            if (await _groupRepo.GetActiveMembershipAsync(studentId, topic.PeriodID) != null)
                throw new Exception("Bạn đã thuộc hoặc đang xin tham gia một nhóm khác trong đợt này.");

            var approved = await _groupRepo.GetMembersAsync(groupId, "Approved");
            if (approved.Count >= group.MaxMember)
                throw new Exception("Nhóm đã đủ thành viên.");

            var id = await _groupRepo.AddMemberAsync(new GroupMember
            {
                GroupID = groupId,
                UserID = studentId,
                Role = "Member",
                Status = "Pending",
                JoinedAt = DateTime.Now
            });

            var leader = approved.FirstOrDefault(x => x.Role == "Leader");
            if (leader != null)
                await _notificationService.CreateNotification(
                    leader.UserID,
                    "Yêu cầu tham gia nhóm",
                    $"Có sinh viên xin tham gia {group.GroupName}.");

            return id;
        }

        public async Task ApproveRequest(int groupMemberId, int leaderId)
        {
            var request = await RequireMember(groupMemberId);
            var group = await RequireGroup(request.GroupID);
            await EnsureGroupPeriodMutable(group);
            await RequireLeader(group.GroupID, leaderId);
            if (request.Status != "Pending")
                throw new Exception("Yêu cầu không còn ở trạng thái chờ duyệt.");

            var approved = await _groupRepo.GetMembersAsync(group.GroupID, "Approved");
            if (approved.Count >= group.MaxMember)
                throw new Exception("Nhóm đã đủ thành viên.");

            await _groupRepo.UpdateMemberStatusAsync(groupMemberId, "Approved");
            await _notificationService.CreateNotification(
                request.UserID,
                "Yêu cầu được duyệt",
                $"Bạn đã được duyệt vào {group.GroupName}.");
        }

        public async Task RejectRequest(int groupMemberId, int leaderId)
        {
            var request = await RequireMember(groupMemberId);
            var group = await RequireGroup(request.GroupID);
            await EnsureGroupPeriodMutable(group);
            await RequireLeader(group.GroupID, leaderId);
            if (request.Status != "Pending")
                throw new Exception("Yêu cầu không còn ở trạng thái chờ duyệt.");

            await _groupRepo.UpdateMemberStatusAsync(groupMemberId, "Rejected");
            await _notificationService.CreateNotification(
                request.UserID,
                "Yêu cầu bị từ chối",
                $"Yêu cầu tham gia {group.GroupName} đã bị từ chối.");
        }

        public async Task CancelRequest(int groupMemberId, int studentId)
        {
            var request = await RequireMember(groupMemberId);
            var group = await RequireGroup(request.GroupID);
            await EnsureGroupPeriodMutable(group);
            if (request.UserID != studentId || request.Status != "Pending")
                throw new Exception("Bạn không thể hủy yêu cầu này.");

            await _groupRepo.UpdateMemberStatusAsync(groupMemberId, "Cancelled");

            var approved = await _groupRepo.GetMembersAsync(group.GroupID, "Approved");
            var leader = approved.FirstOrDefault(x => x.Role == "Leader");
            if (leader != null)
                await _notificationService.CreateNotification(
                    leader.UserID,
                    "Yêu cầu tham gia đã hủy",
                    $"Một sinh viên đã hủy yêu cầu tham gia \"{group.GroupName}\".");
        }

        public async Task LeaveGroup(int groupId, int studentId)
        {
            var group = await RequireGroup(groupId);
            await EnsureGroupPeriodMutable(group);
            var members = await _groupRepo.GetMembersAsync(groupId, "Approved");
            var member = members.FirstOrDefault(x => x.UserID == studentId);
            if (member == null)
                throw new Exception("Bạn không thuộc nhóm này.");
            if (member.Role == "Leader" && members.Count > 1)
                throw new Exception("Hãy chuyển quyền trưởng nhóm trước khi rời nhóm.");

            await _groupRepo.UpdateMemberStatusAsync(member.GroupMemberID, "Left");
            if (members.Count == 1)
                await _groupRepo.UpdateGroupStatusAsync(groupId, "Inactive");

            var leader = members.FirstOrDefault(x => x.Role == "Leader");
            if (leader != null && leader.UserID != studentId)
                await _notificationService.CreateNotification(
                    leader.UserID,
                    "Thành viên rời nhóm",
                    $"Một thành viên đã rời \"{group.GroupName}\".");
            await _notificationService.CreateNotification(
                studentId,
                "Đã rời nhóm",
                $"Bạn đã rời \"{group.GroupName}\".");
        }

        public async Task KickMember(int groupMemberId, int leaderId)
        {
            var member = await RequireMember(groupMemberId);
            var group = await RequireGroup(member.GroupID);
            await EnsureGroupPeriodMutable(group);
            await RequireLeader(member.GroupID, leaderId);
            if (member.UserID == leaderId)
                throw new Exception("Trưởng nhóm không thể tự loại mình.");
            if (member.Status != "Approved")
                throw new Exception("Sinh viên không phải thành viên đang hoạt động.");

            await _groupRepo.UpdateMemberStatusAsync(groupMemberId, "Left");
            await _notificationService.CreateNotification(
                member.UserID,
                "Đã rời nhóm",
                "Bạn đã bị trưởng nhóm loại khỏi nhóm.");
        }

        public async Task TransferLeader(int groupId, TransferGroupLeaderDTO dto)
        {
            var group = await RequireGroup(groupId);
            await EnsureGroupPeriodMutable(group);
            var leader = await RequireLeader(groupId, dto.CurrentLeaderID);
            var members = await _groupRepo.GetMembersAsync(groupId, "Approved");
            var nextLeader = members.FirstOrDefault(x => x.UserID == dto.NewLeaderID);
            if (nextLeader == null)
                throw new Exception("Trưởng nhóm mới phải là thành viên đang hoạt động.");
            if (nextLeader.UserID == leader.UserID)
                throw new Exception("Không thể chuyển quyền cho chính mình.");

            await _groupRepo.UpdateMemberRoleAsync(leader.GroupMemberID, "Member");
            await _groupRepo.UpdateMemberRoleAsync(nextLeader.GroupMemberID, "Leader");
            await _notificationService.CreateNotification(
                nextLeader.UserID,
                "Bạn là trưởng nhóm",
                "Bạn đã được chuyển quyền trưởng nhóm.");
            await _notificationService.CreateNotification(
                leader.UserID,
                "Đã chuyển quyền trưởng nhóm",
                "Bạn đã chuyển quyền trưởng nhóm thành công.");
        }

        public async Task DeleteGroup(int groupId, int ownerId)
        {
            var group = await RequireGroup(groupId);
            var topic = await _topicRepo.GetByIdAsync(group.TopicID)
                ?? throw new Exception("Đề tài không tồn tại.");
            var period = await _periodRepo.GetByIdAsync(topic.PeriodID);
            if (period == null || period.Status != "Open" || period.EndDate <= DateTime.Now)
                throw new Exception("Đợt đăng ký đang bị khóa hoặc đã đóng, không thể xóa nhóm.");
            var periodOwnerId = await _topicRepo.GetOwnerIdByPeriod(topic.PeriodID);
            if (periodOwnerId != ownerId)
                throw new Exception("Chỉ Owner của đợt đăng ký mới được xóa nhóm.");

            var approvedMembers = await _groupRepo.GetMembersAsync(groupId, "Approved");
            if (approvedMembers.Count > 0)
                throw new Exception("Chỉ được xóa nhóm khi nhóm không còn thành viên.");

            await _groupRepo.DeleteGroupAsync(groupId);
        }

        private async Task<TopicGroupDTO> MapGroup(TopicGroup group)
        {
            var members = await _groupRepo.GetMembersAsync(group.GroupID, "Approved");
            return new TopicGroupDTO
            {
                GroupID = group.GroupID,
                TopicID = group.TopicID,
                GroupName = group.GroupName,
                Status = group.Status,
                MaxMember = group.MaxMember,
                CurrentMember = members.Count,
                CreatedAt = group.CreatedAt,
                Members = members.Select(x => new GroupMemberDTO
                {
                    GroupMemberID = x.GroupMemberID,
                    UserID = x.UserID,
                    FullName = x.User?.FullName,
                    Email = x.User?.Email,
                    Role = x.Role,
                    Status = x.Status,
                    JoinedAt = x.JoinedAt
                }).ToList()
            };
        }

        private async Task<TopicGroup> RequireGroup(int groupId)
        {
            return await _groupRepo.GetByIdAsync(groupId)
                ?? throw new Exception("Nhóm không tồn tại.");
        }

        private async Task EnsureGroupPeriodMutable(TopicGroup group)
        {
            var topic = await _topicRepo.GetByIdAsync(group.TopicID)
                ?? throw new Exception("Topic does not exist.");
            var period = await _periodRepo.GetByIdAsync(topic.PeriodID);
            if (period == null || period.Status != "Open" || period.EndDate <= DateTime.Now)
                throw new Exception("Registration period is locked or expired. Group management is read-only.");
        }

        private async Task<GroupMember> RequireMember(int groupMemberId)
        {
            return await _groupRepo.GetMemberByIdAsync(groupMemberId)
                ?? throw new Exception("Thành viên hoặc yêu cầu không tồn tại.");
        }

        private async Task<GroupMember> RequireLeader(int groupId, int userId)
        {
            var members = await _groupRepo.GetMembersAsync(groupId, "Approved");
            return members.FirstOrDefault(x =>
                       x.UserID == userId && x.Role == "Leader")
                   ?? throw new Exception("Bạn không phải trưởng nhóm.");
        }
    }
}
