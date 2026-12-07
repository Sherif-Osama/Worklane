using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Common.Events.Teams;

namespace Worklane.Application.Common.Events.EventHandlers.MembershipLifecycle
{
    public sealed class RemoveProjectMembershipsOnTeamMemberRemovedHandler(IProjectRepository projectRepository)
       : INotificationHandler<DomainEventNotification<TeamMemberRemovedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<TeamMemberRemovedDomainEvent> notification, CancellationToken cancellationToken)
        {
            return projectRepository.RemoveMembershipsByTeamAsync(notification.DomainEvent.TeamId,
                notification.DomainEvent.RemovedUserId, cancellationToken);
        }
    }
}