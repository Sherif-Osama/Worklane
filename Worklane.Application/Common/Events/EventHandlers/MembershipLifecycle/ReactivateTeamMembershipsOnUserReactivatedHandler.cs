using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.MembershipLifecycle
{
    public sealed class ReactivateTeamMembershipsOnUserReactivatedHandler(ITeamRepository teamRepository) :
        INotificationHandler<DomainEventNotification<UserReactivatedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserReactivatedDomainEvent> notification, CancellationToken cancellationToken)
            => teamRepository.ReactivateSuspendedMembershipsAsync(notification.DomainEvent.UserId, cancellationToken);
    }
}