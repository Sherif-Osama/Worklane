using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Common.Events.Tasks;

namespace Worklane.Application.Common.Events.EventHandlers.Caching
{
    public sealed class InvalidateTaskChecklistCacheHandler(IPostCommitCacheInvalidationDispatcher dispatcher)
        : INotificationHandler<DomainEventNotification<TaskChecklistChangedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<TaskChecklistChangedDomainEvent> notification, CancellationToken cancellationToken)
        {
            dispatcher.EnqueueTag(CacheTags.TaskChecklist(notification.DomainEvent.TaskId));
            return Task.CompletedTask;
        }
    }
}