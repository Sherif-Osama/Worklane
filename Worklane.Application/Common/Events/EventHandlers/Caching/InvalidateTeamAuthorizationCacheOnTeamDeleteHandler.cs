using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Common.Events.Teams;

namespace Worklane.Application.Common.Events.EventHandlers.Caching
{
    public sealed class InvalidateTeamAuthorizationCacheOnTeamDeleteHandler(IPostCommitCacheInvalidationDispatcher dispatcher)
        : INotificationHandler<DomainEventNotification<TeamDeletedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<TeamDeletedDomainEvent> notification, CancellationToken cancellationToken)
        {
            dispatcher.EnqueueTag(CacheTags.TeamAuthorization(notification.DomainEvent.teamId));
            return Task.CompletedTask;
        }
    }
}