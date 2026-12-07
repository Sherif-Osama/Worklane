using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.MembershipLifecycle
{
    public sealed class SuspendTeamMembershipsOnUserDeactivatedHandler(ITeamRepository teamRepository) :
        INotificationHandler<DomainEventNotification<UserDeactivatedDomainEvent>>
    {
        public async Task Handle(DomainEventNotification<UserDeactivatedDomainEvent> notification, CancellationToken ct)
        {
            await teamRepository.DeactivateOwnedTeamsAsync(notification.DomainEvent.UserId, ct);
            await teamRepository.SuspendActiveMembershipsAsync(notification.DomainEvent.UserId, ct);
        }
    }
}