using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.ProjectExceptions;

namespace Worklane.Infrastructure.Services.ActivityLog
{
    public sealed class ActivityLogWriter(IProjectRepository projectRepository, IActivityLogRepository activityLogRepository)
        : IActivityLogWriter
    {
        public async Task WriteProjectActivityAsync(Guid projectId, Guid actorUserId, string activityType, string entityType,
            string entityId, string? metadata, CancellationToken cancellationToken)
        {
            var project = await projectRepository.GetByIdAsync(projectId, cancellationToken);

            if (project is null)
                throw new ProjectNotFoundException(projectId);

            var activityLog = new Domain.Entities.ActivityLog(project.TeamId, actorUserId, activityType, entityType, entityId,
                projectId, metadata);

            await activityLogRepository.AddAsync(activityLog, cancellationToken);
        }

        public async Task WriteTeamActivityAsync(Guid teamId, Guid actorUserId, string activityType, string entityType,
            string entityId, string? metadata, CancellationToken cancellationToken)
        {
            var activityLog = new Domain.Entities.ActivityLog(teamId, actorUserId, activityType, entityType, entityId,
                metadata: metadata);

            await activityLogRepository.AddAsync(activityLog, cancellationToken);
        }
    }
}