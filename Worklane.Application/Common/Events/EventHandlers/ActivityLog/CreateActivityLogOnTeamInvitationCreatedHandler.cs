using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Invitations;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnTeamInvitationCreatedHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<TeamInvitationCreatedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<TeamInvitationCreatedDomainEvent> notification,
            CancellationToken cancellationToken)
        {
            var invitation = notification.DomainEvent.Invitation;

            var metadata = JsonSerializer.Serialize(new
            {
                invitedEmail = invitation.InvitedEmail,
                teamRole = invitation.TeamRole.ToString()
            });

            return activityLogWriter.WriteTeamActivityAsync(invitation.TeamId, invitation.InvitedBy,
                ActivityTypes.TeamInvitationCreated, EntityType.TeamInvitation, invitation.Id.ToString(),
                metadata, cancellationToken);
        }
    }
}