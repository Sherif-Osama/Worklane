using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Teams;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnTeamMemberRoleChangedHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<TeamMemberRoleChangedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<TeamMemberRoleChangedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var metadata = JsonSerializer.Serialize(new
            {
                memberUserId = domainEvent.MemberUserId,
                oldRole = domainEvent.OldRole.ToString(),
                newRole = domainEvent.NewRole.ToString()
            });

            return activityLogWriter.WriteTeamActivityAsync(domainEvent.TeamId, domainEvent.ActorUserId,
                ActivityTypes.TeamMemberRoleChanged, EntityType.TeamMember, domainEvent.MemberId.ToString(), metadata, cancellationToken);
        }
    }
}