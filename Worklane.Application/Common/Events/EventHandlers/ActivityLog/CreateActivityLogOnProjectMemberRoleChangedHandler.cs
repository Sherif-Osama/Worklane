using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Projects;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnProjectMemberRoleChangedHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<ProjectMemberRoleChangedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<ProjectMemberRoleChangedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var metadata = JsonSerializer.Serialize(new
            {
                memberUserId = domainEvent.MemberUserId,
                oldRole = domainEvent.OldRole.ToString(),
                newRole = domainEvent.NewRole.ToString()
            });

            return activityLogWriter.WriteProjectActivityAsync(domainEvent.ProjectId, domainEvent.ActorUserId,
                ActivityTypes.ProjectMemberRoleChanged, EntityType.ProjectMember, domainEvent.MemberId.ToString(), metadata, cancellationToken);
        }
    }
}