using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Common.Events.Roles;

namespace Worklane.Application.Common.Events.EventHandlers.Caching
{
    public sealed class InvalidateAllUserPermissionsCacheOnRolePermissionAddedHandler(IPostCommitCacheInvalidationDispatcher dispatcher)
        : INotificationHandler<DomainEventNotification<RolePermissionAddedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<RolePermissionAddedDomainEvent> notification, CancellationToken cancellationToken)
        {
            dispatcher.EnqueueTag(CacheTags.AllUserPermissions);
            return Task.CompletedTask;
        }
    }
}
