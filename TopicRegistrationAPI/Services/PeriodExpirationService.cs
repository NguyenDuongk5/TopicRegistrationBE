using Microsoft.EntityFrameworkCore;
using TopicRegistrationRepo.Data;

namespace TopicRegistrationAPI.Services
{
    public class PeriodExpirationService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public PeriodExpirationService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();
                    var context =
                        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var now = DateTime.Now;

                    var expiredPeriods = await context.TopicPeriods
                        .Where(x =>
                            (x.Status == "Open" || x.Status == "Locked")
                            && x.EndDate <= now)
                        .ToListAsync(stoppingToken);
                    foreach (var period in expiredPeriods)
                    {
                        period.Status = "Closed";
                        period.UpdatedAt = now;
                    }
                    if (expiredPeriods.Count > 0)
                        await context.SaveChangesAsync(stoppingToken);
                }
                catch when (!stoppingToken.IsCancellationRequested)
                {
                    // The next cycle retries transient database failures.
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
