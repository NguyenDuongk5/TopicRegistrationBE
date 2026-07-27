using System.Threading.Tasks;
using TopicRegistrationRepo.Entity;
namespace TopicRegistrationRepo.Repo
{
    public interface ITopicPeriodRepo
    {
        Task<int> CreateAsync(TopicPeriod period);
        Task<TopicPeriod> GetByIdAsync(int id);
        Task UpdateAsync(TopicPeriod period);
        Task DeleteAsync(int id);
        Task<TopicPeriod> GetByIdWithMembersAsync(int id);
        Task<IEnumerable<TopicPeriod>> GetStudentPeriodsAsync(int studentId);
        Task<int?> GetUserFacultyAsync(int userId);
        Task AddMemberAsync(PeriodMember member);
        Task UpdateMemberAsync(PeriodMember member);
        Task<IEnumerable<PeriodMember>> GetPeriodMembersAsync(int periodId, string keyword);

    }
}
