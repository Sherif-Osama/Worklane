using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.MembershipLifecycle
{
    public sealed class SuspendProjectMembershipsOnUserDeactivatedHandler(IProjectRepository projectRepository)
        : INotificationHandler<DomainEventNotification<UserDeactivatedDomainEvent>>
    {
        public async Task Handle(DomainEventNotification<UserDeactivatedDomainEvent> notification, CancellationToken cancellationToken)
        {
            await projectRepository.DeactivateOwnedProjectsAsync(notification.DomainEvent.UserId, cancellationToken);
            await projectRepository.SuspendActiveMembershipsAsync(notification.DomainEvent.UserId, cancellationToken);
        }
    }
}