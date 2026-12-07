using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Entities;

namespace Worklane.Infrastructure.Persistence.Repositories
{
    public sealed class ActivityLogRepository(WorklaneDbContext context) : IActivityLogRepository
    {
        public async Task AddAsync(ActivityLog activityLog, CancellationToken cancellationToken)
        {
            await context.ActivityLogs.AddAsync(activityLog, cancellationToken);
        }
    }
}