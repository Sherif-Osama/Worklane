using MediatR;
using Worklane.Application.Abstractions.Notifications;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Invitations;
using Worklane.Domain.Enums;

namespace Worklane.Application.Common.Events.EventHandlers.Notifications
{
    public sealed class CreateNotificationOnTeamInvitationHandler(INotificationWriter notificationWriter)
        : INotificationHandler<DomainEventNotification<TeamInvitationCreatedDomainEvent>>
    {
        public async Task Handle(DomainEventNotification<TeamInvitationCreatedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var invitation = notification.DomainEvent.Invitation;

            if (invitation.InvitedUserId is not Guid invitedUserId || invitedUserId == Guid.Empty)

                return;

            await notificationWriter.CreateIfEnabledAsync(invitedUserId, NotificationType.TeamInvitation, "New Team Invitation",
                "You have received a new team invitation.", EntityType.TeamInvitation, invitation.Id.ToString(), cancellationToken);
        }
    }
}