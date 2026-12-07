using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.Caching
{
    public sealed class InvalidateUserCacheOnUserDeactivatedHandler(IPostCommitCacheInvalidationDispatcher dispatcher)
        : INotificationHandler<DomainEventNotification<UserDeactivatedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserDeactivatedDomainEvent> notification, CancellationToken cancellationToken)
        {
            dispatcher.EnqueueTag(CacheTags.UserPermissions(notification.DomainEvent.UserId));
            dispatcher.EnqueueTag(CacheTags.UserAuthorization(notification.DomainEvent.UserId));
            return Task.CompletedTask;
        }
    }
}
