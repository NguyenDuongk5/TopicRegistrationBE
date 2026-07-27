using System.Collections.Generic;
using System.Threading.Tasks;
using TopicRegistrationRepo.Entity;
namespace TopicRegistrationRepo.Repo
{
    public interface ITopicRepo
    {
        Task<Topic> GetByIdAsync(int id);
        Task UpdateAsync(Topic topic);
        Task DeleteAsync(int topicId);
        Task<int> CreateAsync(Topic topic);
        Task<IEnumerable<Topic>> GetTopicsAsync(
    int periodId,
    int studentId,
    string keyword,
    string status,
    bool myTopic,
    int pageSize,
    int pageNumber);

        Task<int> CountTopicsAsync(
            int periodId,
            int studentId,
            string keyword,
            string status,
            bool myTopic);
        Task AddMemberAsync(TopicMember member);
        Task<IEnumerable<MyTopic>> GetTopicsByStudentAsync(int studentId);
        //Task<int> CountTopicsAsync(int studentId, string keyword, string status, bool myTopic);
        Task<List<TopicMember>> GetTopicMembersAsync(int topicId);
        Task LeaveTopicAsync(int topicId, int studentId);
        Task UpdateTopicMemberRole(TopicMember member);
        Task LeaveTopicMember(int topicId, int userId);
        Task<IEnumerable<Topic>> GetLecturerTopics(int userId);
        Task UpdateStatusAsync(int id, string v);
        //Task ApproveAsync(int topicId, int supervisorId);
        Task<bool> HasLeader(int topicId);
        Task<int> GetOwnerIdByPeriod(int periodId);
        Task<bool> HasProposedTopicAsync(int studentId, int periodId);
        Task<bool> HasActiveTopicMembershipAsync(int studentId, int periodId);
        Task<int?> GetActiveTopicIdAsync(int studentId, int periodId);

    }
}
