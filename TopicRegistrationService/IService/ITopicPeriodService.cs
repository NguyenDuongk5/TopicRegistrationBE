using System.Threading.Tasks;
using TopicRegistrationService.DTOs.TopicPeriod;

namespace TopicRegistrationService.IService
{
    public interface ITopicPeriodService
    {
        Task<int> CreatePeriod(CreatePeriodDTO dto);
        Task UpdatePeriod(int id, CreatePeriodDTO dto);
        Task DeletePeriod(int id, int ownerId);
        Task LockPeriod(int id);
        Task UnlockPeriod(int id);
        Task<bool> ToggleAllowProposals(int id);
        
        Task<object> GetStudentPeriods(int studentId, StudentPeriodSearchDTO search);
        Task<object> GetPeriodDetail(int periodId, int studentId);
        Task<object> JoinPeriod(int periodId, int studentId);
        Task<object> LeavePeriod(int periodId, int studentId);
        Task<object> GetPeriodMembers(int periodId, string keyword);
    }
}
