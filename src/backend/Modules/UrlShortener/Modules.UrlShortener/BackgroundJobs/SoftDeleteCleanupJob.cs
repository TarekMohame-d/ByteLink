using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Modules.UrlShortener.Infrastructure.Persistence;

namespace Modules.UrlShortener.BackgroundJobs;

[AutomaticRetry(Attempts = 3, OnAttemptsExceeded = AttemptsExceededAction.Fail)]
public class SoftDeleteCleanupJob(UrlShortenerDbContext dbContext, ILogger<SoftDeleteCleanupJob> logger)
{
    private const int RetentionDays = 30;

    [JobDisplayName("Purge Soft-Deleted Short URLs Older Than 30 Days")]
    public async Task ProcessAsync(CancellationToken ct = default)
    {
        try
        {
            var cutoffDate = DateTimeOffset.UtcNow.AddDays(-RetentionDays);

            int deletedCount = await dbContext
                .ShortUrls.Where(x => x.IsDeleted && x.DeletedAtUtc <= cutoffDate)
                .ExecuteDeleteAsync(ct);

            if (deletedCount > 0)
            {
                logger.LogInformation(
                    "Permanently purged {Count} soft-deleted URLs older than {Days} days.",
                    deletedCount,
                    RetentionDays
                );
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during soft-delete retention cleanup.");
            throw;
        }
    }
}
