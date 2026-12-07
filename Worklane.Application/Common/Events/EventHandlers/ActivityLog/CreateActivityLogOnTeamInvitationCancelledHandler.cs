using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Invitations;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnTeamInvitationCancelledHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<TeamInvitationCancelledDomainEvent>>
    {
        public Task Handle(DomainEventNotification<TeamInvitationCancelledDomainEvent> notification,
            CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var metadata = JsonSerializer.Serialize(new
            {
                invitedEmail = domainEvent.InvitedEmail,
                teamRole = domainEvent.TeamRole.ToString()
            });

            return activityLogWriter.WriteTeamActivityAsync(domainEvent.TeamId, domainEvent.ActorUserId,
                ActivityTypes.TeamInvitationCancelled, EntityType.TeamInvitation, domainEvent.InvitationId.ToString(), metadata,
                cancellationToken);
        }
    }
}