using TopicRegistrationService.DTOs.Group;

namespace TopicRegistrationService.IService
{
    public interface IGroupService
    {
        Task<int> CreateGroup(CreateGroupDTO dto);
        Task<object> GetTopicGroups(int topicId);
        Task<object> GetGroupDetail(int groupId);
        Task<object> GetPendingRequests(int groupId, int leaderId);
        Task<object?> GetActiveMembership(int studentId, int periodId);
        Task<int> RequestJoin(int groupId, int studentId);
        Task ApproveRequest(int groupMemberId, int leaderId);
        Task RejectRequest(int groupMemberId, int leaderId);
        Task CancelRequest(int groupMemberId, int studentId);
        Task LeaveGroup(int groupId, int studentId);
        Task KickMember(int groupMemberId, int leaderId);
        Task TransferLeader(int groupId, TransferGroupLeaderDTO dto);
        Task DeleteGroup(int groupId, int ownerId);
    }
}
