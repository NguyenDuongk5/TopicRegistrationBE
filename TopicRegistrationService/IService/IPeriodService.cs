using TopicRegistrationService.DTOs.Period;
using TopicRegistrationService.DTOs.TopicPeriod;

public interface IPeriodService
{
    Task<IEnumerable<PeriodListDTO>> GetPeriods(int userId);
    Task<int> CreatePeriod(CreatePeriodDTO dto);
    Task PublishPeriod(int periodId, int ownerId);
    Task DeleteDraftPeriod(int periodId, int ownerId);

}
