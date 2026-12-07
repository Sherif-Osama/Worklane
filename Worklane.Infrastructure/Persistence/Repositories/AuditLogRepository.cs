using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Entities;
namespace Worklane.Infrastructure.Persistence.Repositories
{
    public sealed class AuditLogRepository(WorklaneDbContext context) : IAuditLogRepository
    {
        public async Task AddAsync(AuditLog auditLog, CancellationToken cancellationToken)
        {
            await context.AuditLogs.AddAsync(auditLog, cancellationToken);
        }
    }
}