using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.MembershipLifecycle
{
    public sealed class RemoveTeamMembershipsOnUserDeletedHandler(ITeamRepository teamRepository)
        : INotificationHandler<DomainEventNotification<UserDeletedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserDeletedDomainEvent> notification, CancellationToken ct) =>
            teamRepository.RemoveActiveMembershipsAsync(notification.DomainEvent.UserId, ct);
    }
}