using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Projects;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnProjectCreatedHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<ProjectCreatedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<ProjectCreatedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var metadata = JsonSerializer.Serialize(new
            {
                projectName = domainEvent.ProjectName
            });

            return activityLogWriter.WriteProjectActivityAsync(domainEvent.ProjectId, domainEvent.ActorUserId,
                ActivityTypes.ProjectCreated, EntityType.Project, domainEvent.ProjectId.ToString(), metadata, cancellationToken);
        }
    }
}