using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.Caching
{
    public sealed class InvalidateUserPermissionsCacheOnUserRoleAssignedHandler(IPostCommitCacheInvalidationDispatcher dispatcher)
        : INotificationHandler<DomainEventNotification<UserRoleAssignedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserRoleAssignedDomainEvent> notification, CancellationToken cancellationToken)
        {
            dispatcher.EnqueueTag(CacheTags.UserPermissions(notification.DomainEvent.UserId));
            return Task.CompletedTask;
        }
    }
}
