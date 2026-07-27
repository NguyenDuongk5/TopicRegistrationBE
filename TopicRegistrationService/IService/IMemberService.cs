using System;
using System.Threading.Tasks;
using TopicRegistrationService.DTOs.Topic;

namespace TopicRegistrationService.IService
{
    public interface IMemberService
    {
        Task<string> RequestToJoinTopicAsync(int studentId, JoinRequestDTO dto);
        Task<string> ApproveMemberAsync(int leaderId, int topicMemberId, string action);
    }
}