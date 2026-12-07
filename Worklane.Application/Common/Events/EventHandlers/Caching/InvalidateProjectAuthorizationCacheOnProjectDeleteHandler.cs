using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Common.Events.Projects;

namespace Worklane.Application.Common.Events.EventHandlers.Caching
{
    public sealed class InvalidateProjectAuthorizationCacheOnProjectDeleteHandler(IPostCommitCacheInvalidationDispatcher dispatcher)
        : INotificationHandler<DomainEventNotification<ProjectDeletedDomainEvent>>
    {
        public async Task Handle(DomainEventNotification<ProjectDeletedDomainEvent> notification, CancellationToken cancellationToken)
        {
            dispatcher.EnqueueTag(CacheTags.ProjectAuthorization(notification.DomainEvent.projectId));
        }
    }
}