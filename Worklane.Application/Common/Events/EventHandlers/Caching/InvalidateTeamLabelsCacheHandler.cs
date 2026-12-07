using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Common.Events.Teams;

namespace Worklane.Application.Common.Events.EventHandlers.Caching
{
    public sealed class InvalidateTeamLabelsCacheHandler(IPostCommitCacheInvalidationDispatcher dispatcher) : INotificationHandler<DomainEventNotification<TeamLabelsChangedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<TeamLabelsChangedDomainEvent> notification, CancellationToken cancellationToken)
        {
            dispatcher.EnqueueTag(CacheTags.TeamLabels(notification.DomainEvent.TeamId));
            return Task.CompletedTask;
        }
    }
}