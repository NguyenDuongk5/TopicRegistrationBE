using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopicRegistrationRepo.Entity;
using TopicRegistrationRepo.Repo;
using TopicRegistrationService.DTOs.Topic;
using TopicRegistrationService.DTOs.Group;
using TopicRegistrationService.IService;

namespace TopicRegistrationService.Service
{
    public class TopicService : ITopicService
    {
        private readonly ITopicRepo _topicRepo;
        private readonly IGroupRepo _groupRepo;
        private readonly ITopicPeriodRepo _periodRepo;
        private readonly INotificationService _notificationService;

        public TopicService(
            ITopicRepo topicRepo,
            IGroupRepo groupRepo,
            ITopicPeriodRepo periodRepo,
            INotificationService notificationService)
        {
            _topicRepo = topicRepo;
            _groupRepo = groupRepo;
            _periodRepo = periodRepo;
            _notificationService = notificationService;
        }

        public async Task CompleteTopic(int topicId)
        {
            var topic = await _topicRepo.GetByIdAsync(topicId);
            if (topic == null)
                throw new Exception("Đề tài không tồn tại");

            topic.Status = "Completed";
            await _topicRepo.UpdateAsync(topic);
            var members = await _topicRepo.GetTopicMembersAsync(topicId);

            foreach (var member in members.Where(x => x.Status == "Approved"))
            {
                await _notificationService.CreateNotification(
                    member.UserID,
                    "Đề tài hoàn thành",
                    $"Đề tài \"{topic.Title}\" đã được hoàn thành."
                );
            }
        }

        // Other methods will be implemented here
        public async Task<object> GetLecturerTopics(int userId)
        {
            var topics = await _topicRepo.GetLecturerTopics(userId);

            var result = new List<object>();

            foreach (var topic in topics)
            {
                var ownerId = await _topicRepo.GetOwnerIdByPeriod(topic.PeriodID);
                var period = await _periodRepo.GetByIdAsync(topic.PeriodID);
                var groups = await _groupRepo.GetByTopicIdAsync(topic.TopicID);
                var members =
                    await _topicRepo.GetTopicMembersAsync(topic.TopicID);

                var currentMember =
                    members.Count(x => x.Status == "Approved");

                result.Add(new
                {
                    TopicID = topic.TopicID,

                    PeriodID = topic.PeriodID,
                    OwnerID = ownerId,

                    PeriodName = topic.PeriodName,
                    PeriodStatus = period?.Status,

                    FacultyName = topic.FacultyName,

                    Title = topic.Title,
                    CreatorID = topic.CreatorID,

                    Description = topic.Description,

                    Status = topic.Status,

                    CreatorName = topic.CreatorName,

                    SupervisorName = topic.SupervisorName,

                    CurrentMember = currentMember,
                    GroupCount = groups.Count,
                    MaxGroup = topic.MaxGroup,

                    MaxMember = topic.MaxMember,

                    CreatedAt = topic.CreatedAt,
                    CreatorRole = topic.CreatorRole
                });
            }

            return result;
        }

        public async Task ApproveTopic(int id, int lecturerId)
        {
            var topic = await _topicRepo.GetByIdAsync(id);

            if (topic == null)
            {
                throw new Exception("Không tìm thấy đề tài");
            }
            await EnsurePeriodMutable(topic.PeriodID);


            if (topic.Status != "Pending")
            {
                throw new Exception("Đề tài không ở trạng thái chờ duyệt");
            }
            if (topic.Creator?.Role == "Student" &&
                await _topicRepo.HasActiveTopicMembershipAsync(topic.CreatorID, topic.PeriodID))
            {
                throw new Exception("Người đề xuất đã thuộc hoặc đang xin tham gia một đề tài khác trong đợt này.");
            }


            // Người duyệt trở thành người hướng dẫn
            topic.SupervisorID = lecturerId;

            topic.Status = "InProgress";

            topic.ReviewDate = DateTime.Now;

            topic.UpdatedAt = DateTime.Now;


            await _topicRepo.UpdateAsync(topic);
            var groups = await _groupRepo.GetByTopicIdAsync(topic.TopicID);
            foreach (var group in groups.Where(x => x.Status == "Pending"))
                await _groupRepo.UpdateGroupStatusAsync(group.GroupID, "Active");
            if (topic.Creator?.Role == "Student")
            {
                await _topicRepo.AddMemberAsync(new TopicMember
                {
                    TopicID = topic.TopicID,
                    UserID = topic.CreatorID,
                    Role = "Leader",
                    Status = "Approved",
                    JoinDate = DateTime.Now,
                    ApprovedDate = DateTime.Now
                });
            }
            await _notificationService.CreateNotification(
                topic.CreatorID,
                "Đề tài được duyệt",
                $"Đề tài \"{topic.Title}\" đã được duyệt."
            );


        }
        
        public async Task RejectTopic(int id)
        {
            var topic = await _topicRepo.GetByIdAsync(id);

            if (topic == null)
            {
                throw new Exception("Không tìm thấy đề tài");
            }
            await EnsurePeriodMutable(topic.PeriodID);

            if (topic.Status != "Pending")
            {
                throw new Exception("Đề tài không ở trạng thái chờ duyệt");
            }

            await _topicRepo.UpdateStatusAsync(id, "Rejected");
            await _notificationService.CreateNotification(
                topic.CreatorID,
                "Đề tài bị từ chối",
                $"Đề tài \"{topic.Title}\" đã bị từ chối."
            );
        }
        //public async Task<int> CreateTopic(CreateTopicDTO dto)
        //{
        //    var topic = new Topic
        //    {
        //        PeriodID = dto.PeriodID,
        //        CreatorID = dto.CreatorID,
        //        Title = dto.Title,
        //        Description = dto.Description,
        //        MaxMember = dto.MaxMember,
        //        Status = dto.CreatorRole == "Student" ? "Pending" : "InProgress",
        //        CreatedAt = DateTime.Now,
        //        UpdatedAt = DateTime.Now
        //    };

        //    // Nếu là giảng viên tạo thì tự động là supervisor
        //    if (dto.CreatorRole == "Lecturer")
        //    {
        //        topic.SupervisorID = dto.CreatorID;
        //    }

        //    return await _topicRepo.CreateAsync(topic);
        //}
        public async Task<object> GetTopicMembers(int topicId)
        {
            var members = await _topicRepo.GetTopicMembersAsync(topicId);

            return members.Select(m => new TopicMemberDTO
            {
                UserID = m.UserID,
                FullName = m.User?.FullName,
                Role = m.Role,
                Status = m.Status,
                Email = m.User?.Email,
                JoinDate = m.JoinDate
            }).ToList();
        }
        public async Task<object> GetTopics(StudentTopicSearchDTO search)
        {
            var topics = await _topicRepo.GetTopicsAsync(
                search.PeriodID,
                search.StudentID,
                search.Keyword,
                search.Status,
                search.MyTopic,
                search.PageSize,
                search.PageNumber
            );
            var result = new List<StudentTopicDTO>();

            foreach (var topic in topics)
            {
                var groups = await _groupRepo.GetByTopicIdAsync(topic.TopicID);
                var activeGroupMembership =
                    await _groupRepo.GetActiveMembershipAsync(search.StudentID, topic.PeriodID);
                var hasGroupMembership =
                    activeGroupMembership != null &&
                    groups.Any(group => group.GroupID == activeGroupMembership.GroupID);
                var members =
                    await _topicRepo.GetTopicMembersAsync(topic.TopicID);

                var currentMember =
                    members.Count(x => x.Status == "Approved");

                var joined =
                    members.Any(x =>
                        x.UserID == search.StudentID &&
                        x.Status == "Approved");

                result.Add(new StudentTopicDTO
                {
                    TopicID = topic.TopicID,
                    CreatorID = topic.CreatorID,
                    Title = topic.Title,
                    Description = topic.Description,

                    Status = topic.Status,

                    CreatorName = topic.CreatorName,

                    SupervisorName = topic.SupervisorName,

                    CurrentMember = currentMember,

                    MaxMember = topic.MaxMember,
                    GroupCount = groups.Count,
                    MaxGroup = topic.MaxGroup,

                    Joined = joined,
                    HasGroupMembership = hasGroupMembership,

                    CanJoin =
                        topic.Status == "InProgress"
                        &&
                        currentMember < topic.MaxMember
                        &&
                        !joined,

                    CreatedAt = topic.CreatedAt,

                    MyRole =
                        members
                        .FirstOrDefault(x =>
                            x.UserID == search.StudentID &&
                            x.Status == "Approved")
                        ?.Role,

                    PeriodID = topic.PeriodID
                });
            }

            var totalCount = await _topicRepo.CountTopicsAsync(
                search.PeriodID,
                search.StudentID,
                search.Keyword,
                search.Status,
                search.MyTopic
            );

            return new
            {
                items = result,
                totalPage = (int)Math.Ceiling((double)totalCount / search.PageSize)
            };
        }
        public async Task<object> GetTopicDetail(int topicId)
        {
            var topic = await _topicRepo.GetByIdAsync(topicId);
            if (topic == null)
                throw new Exception("Đề tài không tồn tại");

            var groups = await GetGroupDtos(topicId);
            return new TopicDetailDTO
            {
                TopicID = topic.TopicID,
                Title = topic.Title,
                Description = topic.Description,
                Status = topic.Status,
                CreatorName = topic.Creator?.FullName,
                SupervisorName = topic.Supervisor?.FullName,
                MaxMember = topic.MaxMember,
                CreatedAt = topic.CreatedAt,
                Members = topic.TopicMembers?
                    .Where(tm => tm.Status == "Approved")
                    .Select(tm => new TopicMemberDTO
                    {
                        UserID = tm.UserID,
                        FullName = tm.User?.FullName,
                        Role = tm.Role,
                        JoinDate = tm.JoinDate
                    }).ToList() ?? new List<TopicMemberDTO>(),
                GroupCount = groups.Count,
                MaxGroup = topic.MaxGroup,
                Groups = groups
            };
        }
        public async Task<object> GetStudentTopicDetail(int topicId,int studentId)
        {
            var topic = await _topicRepo.GetByIdAsync(topicId);

            if (topic == null)
                throw new Exception("Không tìm thấy đề tài.");

            var activeTopicId =
                await _topicRepo.GetActiveTopicIdAsync(studentId, topic.PeriodID);
            if (activeTopicId.HasValue && activeTopicId.Value != topicId)
                throw new Exception(
                    "Bạn đã tham gia hoặc đang chờ duyệt ở đề tài khác trong đợt đăng ký này.");

            var members =
                await _topicRepo.GetTopicMembersAsync(topicId);
            var groupDtos = await GetGroupDtos(topicId);
            var myGroup = groupDtos.FirstOrDefault(g =>
                g.Members.Any(m => m.UserID == studentId));

            var approved =
                members.Where(x => x.Status == "Approved").ToList();

            var myMember =
    members.FirstOrDefault(x =>
        x.UserID == studentId &&
        x.Status == "Approved");

            var joined =
                myMember != null &&
                myMember.Status == "Approved";

            var pendingMember =
    members.FirstOrDefault(x =>
        x.UserID == studentId &&
        x.Status == "Pending");


            var pending =
                pendingMember != null;
            var period = await _periodRepo.GetByIdAsync(topic.PeriodID);

            var isLeader =
                myMember?.Role == "Leader";

            var myRole =
                myMember?.Role;

            var canJoin =
                topic.Status == "InProgress" &&
                approved.Count < topic.MaxMember &&
                myMember == null;

            return new
            {
                topic.TopicID,
                topic.Title,
                topic.Description,
                topic.Status,
                topic.MaxMember,
                topic.CreatedAt,

                CreatorID = topic.CreatorID,
                CreatorName = topic.CreatorName,

                SupervisorID = topic.SupervisorID,
                SupervisorName = topic.SupervisorName,

                PeriodID = topic.PeriodID,
                PeriodStatus = period?.Status,
                PeriodEndDate = period?.EndDate,

                CurrentMember = approved.Count,

                Joined = joined,
                Pending = pending,
                IsLeader = isLeader,
                MyRole = myRole,
                CanJoin = canJoin,
                GroupCount = groupDtos.Count,
                MaxGroup = topic.MaxGroup,
                Groups = groupDtos,
                MyGroupID = myGroup?.GroupID,

                Members = approved.Select(x => new
                {
                    x.TopicMemberID,
                    x.UserID,
                    x.Role,
                    x.Status,
                    x.JoinDate,

                    FullName = x.User?.FullName,
                    Email = x.User?.Email,
                    Avatar = x.User?.Avatar
                }).ToList()
            };
        }
        public async Task DeleteTopic(int topicId, int userId)
        {
            var topic = await _topicRepo.GetByIdAsync(topicId);

            if (topic == null)
                throw new Exception("Đề tài không tồn tại.");
            await EnsurePeriodMutable(topic.PeriodID);
            if (topic.CreatorID != userId)
                throw new Exception("Chỉ người tạo đề tài mới được xóa.");
            if (topic.Status != "Pending")
                throw new Exception("Chỉ được xóa đề tài đang chờ công khai.");

            var groups = await _groupRepo.GetByTopicIdAsync(topicId);
            if (groups.Any())
                throw new Exception("Không thể xóa đề tài đã có nhóm.");

            var members = await _topicRepo.GetTopicMembersAsync(topicId);
            if (members.Any(x => x.Status == "Approved"))
                throw new Exception("Không thể xóa đề tài đã có thành viên.");

            await _topicRepo.DeleteAsync(topicId);
            await _notificationService.CreateNotification(
                userId,
                "Đã xóa đề tài",
                $"Đề tài \"{topic.Title}\" đã được xóa.");
        }
        public Task RequestJoinTopic(int topicId, int studentId) => throw new NotImplementedException();
        public Task CancelJoinRequest(int topicMemberId, int studentId) => throw new NotImplementedException();
        public async Task LeaveTopic(int topicId, int studentId)
        {
            var members = await _topicRepo.GetTopicMembersAsync(topicId);

            var me = members.FirstOrDefault(x =>
                x.UserID == studentId &&
                x.Status == "Approved");

            if (me == null)
                throw new Exception("Bạn không thuộc đề tài này.");


            var topic = await _topicRepo.GetByIdAsync(topicId);

            if (topic.Status == "Completed")
                throw new Exception("Đề tài đã hoàn thành, không thể rời.");

            var groups = await _groupRepo.GetByTopicIdAsync(topicId);
            var activeGroupMembership =
                await _groupRepo.GetActiveMembershipAsync(studentId, topic.PeriodID);
            if (activeGroupMembership != null &&
                groups.Any(group => group.GroupID == activeGroupMembership.GroupID))
            {
                throw new Exception(
                    "Bạn phải rời hoặc hủy yêu cầu tham gia nhóm trước khi rời đề tài.");
            }


            if (me.Role == "Leader")
            {
                bool hasOtherMember = members.Any(x =>
                    x.Status == "Approved" &&
                    x.UserID != studentId);

                if (hasOtherMember)
                    throw new Exception(
                        "Bạn là Leader. Hãy chuyển quyền Leader trước khi rời đề tài.");
            }


            // 1. Cập nhật TopicMember thành Left
            await _topicRepo.LeaveTopicMember(
                topicId,
                studentId
            );
            var leader = members.FirstOrDefault(x =>
                x.Role == "Leader" &&
                x.Status == "Approved");

                        if (leader != null)
                        {
                            await _notificationService.CreateNotification(
                                leader.UserID,
                                "Thành viên rời đề tài",
                                $"Có một thành viên đã rời đề tài \"{topic.Title}\"."
                            );
                        }

            // 2. Đếm lại thành viên hiện tại
            var remainingMembers = await _topicRepo.GetTopicMembersAsync(topicId);

            int currentMember = remainingMembers.Count(x =>
                x.Status == "Approved");


            // 3. Nếu không còn ai thì cập nhật trạng thái Topic
            if (currentMember == 0)
            {
                topic.Status = "Pending";
                await _topicRepo.UpdateAsync(topic);
            }
        }
        public Task ApproveJoinRequest(int topicMemberId, int leaderId) => throw new NotImplementedException();
        public Task RejectJoinRequest(int topicMemberId, int leaderId) => throw new NotImplementedException();
        public Task KickMember(int topicMemberId, int leaderId) => throw new NotImplementedException();
        public async Task TransferLeader(StudentTransferLeaderDTO dto)
        {
            var members = await _topicRepo.GetTopicMembersAsync(dto.TopicID);


            // Leader hiện tại
            var oldLeader = members.FirstOrDefault(x =>
                x.UserID == dto.LeaderID &&
                x.Role == "Leader" &&
                x.Status == "Approved");


            if (oldLeader == null)
                throw new Exception("Leader hiện tại không tồn tại");


            // Người được chuyển quyền
            var newLeader = members.FirstOrDefault(x =>
                x.UserID == dto.NewLeaderID &&
                x.Status == "Approved");


            if (newLeader == null)
                throw new Exception("Thành viên mới không tồn tại trong đề tài");


            // Không cho chuyển cho chính mình
            if (dto.LeaderID == dto.NewLeaderID)
                throw new Exception("Không thể chuyển Leader cho chính mình");


            // Đổi quyền
            oldLeader.Role = "Member";

            newLeader.Role = "Leader";


            await _topicRepo.UpdateTopicMemberRole(oldLeader);

            await _topicRepo.UpdateTopicMemberRole(newLeader);
            await _notificationService.CreateNotification(
                dto.NewLeaderID,
                "Bạn là Leader",
                $"Bạn đã được chuyển quyền Leader của đề tài."
            );
        }
        public Task<object> GetPendingMembers(int topicId, int leaderId) => throw new NotImplementedException();
        public Task<object> GetTopicPermission(int topicId, int studentId) => throw new NotImplementedException();
        public Task<object> GetApprovedMembers(int topicId) => throw new NotImplementedException();

        public async Task<object> GetMyTopics(int studentId)
        {
            var topics = await _topicRepo.GetTopicsByStudentAsync(studentId);

            var result = new List<StudentTopicDTO>();

            foreach (var topic in topics)
            {
                var groups = await _groupRepo.GetByTopicIdAsync(topic.TopicID);
                var activeGroupMembership =
                    await _groupRepo.GetActiveMembershipAsync(studentId, topic.PeriodID);
                var hasGroupMembership =
                    activeGroupMembership != null &&
                    groups.Any(group => group.GroupID == activeGroupMembership.GroupID);
                var members =
                    await _topicRepo.GetTopicMembersAsync(topic.TopicID);


                var currentMember =
                    members.Count(tm => tm.Status == "Approved");


                var joined =
                    members.Any(tm =>
                        tm.UserID == studentId &&
                        tm.Status == "Approved");


                result.Add(new StudentTopicDTO
                {
                    TopicID = topic.TopicID,
                    CreatorID = topic.CreatorID,

                    Title = topic.Title,

                    Description = topic.Description,

                    Status = topic.Status,


                    CreatorName = topic.CreatorName,

                    SupervisorName = topic.SupervisorName,


                    // thông tin đợt đăng ký
                    PeriodID = topic.PeriodID,

                    PeriodName = topic.PeriodName,

                    FacultyName = topic.FacultyName,


                    CurrentMember = currentMember,

                    MaxMember = topic.MaxMember,
                    GroupCount = groups.Count,
                    MaxGroup = topic.MaxGroup,


                    Joined = joined,
                    HasGroupMembership = hasGroupMembership,


                    CanJoin =
                        topic.Status == "InProgress"
                        &&
                        currentMember < topic.MaxMember
                        &&
                        !joined,


                    CreatedAt = topic.CreatedAt,


                    MyRole =
                        members
                        .FirstOrDefault(tm => tm.UserID == studentId)
                        ?.Role
                });
            }


            return result;
        }
        public async Task<int> CreateTopic(CreateTopicDTO dto)
        {
            await EnsurePeriodMutable(dto.PeriodID);
            if (dto.MaxGroup < 1)
                throw new Exception("Số nhóm tối đa phải lớn hơn 0.");

            // Lấy OwnerID của đợt đăng ký
            var ownerId = await _topicRepo.GetOwnerIdByPeriod(dto.PeriodID);

            if (ownerId == 0)
                throw new Exception("Đợt đăng ký không tồn tại");

            var topic = new Topic
            {
                PeriodID = dto.PeriodID,
                CreatorID = dto.CreatorID,
                Title = dto.Title,
                Description = dto.Description,
                // Sức chứa thành viên được cấu hình riêng ở từng nhóm.
                MaxMember = 0,
                MaxGroup = dto.MaxGroup,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };


            // ============================
            // Sinh viên tạo
            // ============================
            if (dto.CreatorRole == "Student")
            {
                topic.Status = "Pending";
                topic.SupervisorID = null;
            }


            // ============================
            // Giảng viên tạo
            // ============================
            else if (dto.CreatorRole == "Lecturer")
            {
                // Owner của đợt đăng ký tạo
                if (dto.CreatorID == ownerId)
                {
                    topic.Status = "InProgress";
                    topic.SupervisorID = dto.CreatorID;
                }
                else
                {
                    // Giảng viên khác tạo
                    topic.Status = "Pending";
                    topic.SupervisorID = null;
                }
            }

            if (dto.CreatorRole == "Student")
            {
                if (await _topicRepo.HasProposedTopicAsync(dto.CreatorID, dto.PeriodID))
                    throw new Exception("Bạn chỉ được đề xuất một đề tài trong đợt đăng ký này.");
                if (await _topicRepo.HasActiveTopicMembershipAsync(dto.CreatorID, dto.PeriodID))
                    throw new Exception("Bạn đã thuộc hoặc đang xin tham gia một đề tài khác trong đợt này.");
                if (await _groupRepo.GetActiveMembershipAsync(dto.CreatorID, dto.PeriodID) != null)
                    throw new Exception("Sinh viên đã thuộc hoặc đang xin tham gia một nhóm khác trong đợt này.");
            }

            var id = await _topicRepo.CreateAsync(topic);
            await _notificationService.CreateNotification(
                dto.CreatorID,
                "Đã tạo đề tài",
                topic.Status == "Pending"
                    ? $"Đề tài \"{topic.Title}\" đã được gửi và đang chờ duyệt."
                    : $"Đề tài \"{topic.Title}\" đã được tạo thành công.");
            if (dto.CreatorID != ownerId)
            {
                await _notificationService.CreateNotification(
                    ownerId,
                    "Có đề tài mới cần duyệt",
                    $"Đề tài \"{topic.Title}\" đang chờ bạn duyệt."
                );
            }

            return id;
        }
        public async Task UpdateTopic(int topicId, int userId, UpdateTopicDTO dto)
        {
            var topic = await _topicRepo.GetByIdAsync(topicId);

            if (topic == null)
                throw new Exception("Đề tài không tồn tại.");
            await EnsurePeriodMutable(topic.PeriodID);
            if (topic.CreatorID != userId)
                throw new Exception("Chỉ người tạo đề tài mới được chỉnh sửa.");
            if (topic.Status != "Pending")
                throw new Exception("Chỉ được chỉnh sửa đề tài đang chờ duyệt.");
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new Exception("Tên đề tài không được để trống.");
            if (dto.MaxGroup < 1)
                throw new Exception("Số nhóm tối đa phải lớn hơn 0.");

            var groups = await _groupRepo.GetByTopicIdAsync(topicId);
            if (dto.MaxGroup < groups.Count())
                throw new Exception("Số nhóm tối đa không được nhỏ hơn số nhóm hiện có.");

            topic.Title = dto.Title.Trim();
            topic.Description = dto.Description?.Trim() ?? "";
            topic.MaxGroup = dto.MaxGroup;
            topic.UpdatedAt = DateTime.Now;

            await _topicRepo.UpdateAsync(topic);
            await _notificationService.CreateNotification(
                userId,
                "Đã cập nhật đề tài",
                $"Đề tài \"{topic.Title}\" đã được cập nhật.");
        }
        public Task JoinTopic(int topicId, int studentId)
        {
            return Task.FromException(new Exception(
                "API tham gia đề tài đã ngừng sử dụng. Hãy chọn nhóm và gọi /api/group/{groupId}/request."));
        }

        private async Task EnsurePeriodMutable(int periodId)
        {
            var period = await _periodRepo.GetByIdAsync(periodId);
            if (period == null)
                throw new Exception("Đợt đăng ký không tồn tại.");
            if (period.Status != "Open" || period.EndDate <= DateTime.Now)
                throw new Exception(
                    "Đợt đăng ký đang bị khóa hoặc đã đóng, không thể thực hiện thay đổi.");
        }

        private async Task<List<TopicGroupDTO>> GetGroupDtos(int topicId)
        {
            var groups = await _groupRepo.GetByTopicIdAsync(topicId);
            var result = new List<TopicGroupDTO>();

            foreach (var group in groups)
            {
                var members = await _groupRepo.GetMembersAsync(group.GroupID, "Approved");
                result.Add(new TopicGroupDTO
                {
                    GroupID = group.GroupID,
                    TopicID = group.TopicID,
                    GroupName = group.GroupName,
                    Status = group.Status,
                    MaxMember = group.MaxMember,
                    CurrentMember = members.Count,
                    CreatedAt = group.CreatedAt,
                    Members = members.Select(member => new GroupMemberDTO
                    {
                        GroupMemberID = member.GroupMemberID,
                        UserID = member.UserID,
                        FullName = member.User?.FullName,
                        Email = member.User?.Email,
                        Role = member.Role,
                        Status = member.Status,
                        JoinedAt = member.JoinedAt
                    }).ToList()
                });
            }

            return result;
        }
    }
}
