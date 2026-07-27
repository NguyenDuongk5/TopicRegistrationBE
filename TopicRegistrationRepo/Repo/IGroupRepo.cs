using TopicRegistrationRepo.Entity;

namespace TopicRegistrationRepo.Repo
{
    public interface IGroupRepo
    {
        Task<TopicGroup> GetByIdAsync(int groupId);
        Task<IReadOnlyList<TopicGroup>> GetByTopicIdAsync(int topicId);
        Task<IReadOnlyList<GroupMember>> GetMembersAsync(int groupId, string? status = null);
        Task<GroupMember> GetMemberByIdAsync(int groupMemberId);
        Task<GroupMember> GetActiveMembershipAsync(int userId, int periodId);
        Task<int> CreateGroupAsync(TopicGroup group);
        Task<int> AddMemberAsync(GroupMember member);
        Task UpdateMemberStatusAsync(int groupMemberId, string status);
        Task UpdateMemberRoleAsync(int groupMemberId, string role);
        Task UpdateGroupStatusAsync(int groupId, string status);
        Task DeleteGroupAsync(int groupId);
        Task<int> CountGroupsAsync();
        Task<int> CountGroupsByStatusAsync(string status);
    }
}
