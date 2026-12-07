using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Projects;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnProjectMemberRemovedHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<ProjectMemberRemovedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<ProjectMemberRemovedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var metadata = JsonSerializer.Serialize(new
            {
                removedUserId = domainEvent.RemovedUserId
            });

            return activityLogWriter.WriteProjectActivityAsync(domainEvent.ProjectId, domainEvent.ActorUserId,
                ActivityTypes.ProjectMemberRemoved, EntityType.ProjectMember, domainEvent.MemberId.ToString(), metadata, cancellationToken);
        }
    }
}
