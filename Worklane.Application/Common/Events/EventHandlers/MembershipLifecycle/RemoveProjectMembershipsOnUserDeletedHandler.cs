using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.MembershipLifecycle
{
    public sealed class RemoveProjectMembershipsOnUserDeletedHandler(IProjectRepository projectRepository)
        : INotificationHandler<DomainEventNotification<UserDeletedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserDeletedDomainEvent> notification, CancellationToken cancellationToken)
            => projectRepository.RemoveActiveMembershipsAsync(notification.DomainEvent.UserId, cancellationToken);
    }
}