using System.Threading.Tasks;
using TopicRegistrationService.DTOs.Topic;

namespace TopicRegistrationService.IService
{
    public interface ITopicService
    {
        Task<object> GetLecturerTopics(int userId);
        Task ApproveTopic(int id, int lecturerId);
        Task RejectTopic(int id);
        Task<int> CreateTopic(CreateTopicDTO dto);
        Task UpdateTopic(int topicId, int userId, UpdateTopicDTO dto);
        Task<object> GetTopicMembers(int topicId);
        Task<object> GetTopics(StudentTopicSearchDTO search);
        Task<object> GetMyTopics(int studentId);
        Task<object> GetTopicDetail(int topicId);
        Task<object> GetStudentTopicDetail(int topicId, int studentId);
        Task DeleteTopic(int topicId, int userId);
        Task JoinTopic(int topicId, int studentId);
        Task RequestJoinTopic(int topicId, int studentId);
        Task CancelJoinRequest(int topicMemberId, int studentId);
        Task LeaveTopic(int topicId, int studentId);
        Task ApproveJoinRequest(int topicMemberId, int leaderId);
        Task RejectJoinRequest(int topicMemberId, int leaderId);
        Task KickMember(int topicMemberId, int leaderId);
        Task TransferLeader(StudentTransferLeaderDTO dto);
        Task<object> GetPendingMembers(int topicId, int leaderId);
        Task<object> GetTopicPermission(int topicId, int studentId);
        Task<object> GetApprovedMembers(int topicId);
        Task CompleteTopic(int topicId);


    }
}
