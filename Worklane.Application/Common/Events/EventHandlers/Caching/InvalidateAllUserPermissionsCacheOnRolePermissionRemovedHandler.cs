using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Common.Events.Roles;

namespace Worklane.Application.Common.Events.EventHandlers.Caching
{
    public sealed class InvalidateAllUserPermissionsCacheOnRolePermissionRemovedHandler(IPostCommitCacheInvalidationDispatcher dispatcher)
        : INotificationHandler<DomainEventNotification<RolePermissionRemovedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<RolePermissionRemovedDomainEvent> notification, CancellationToken cancellationToken)
        {
            dispatcher.EnqueueTag(CacheTags.AllUserPermissions);
            return Task.CompletedTask;
        }
    }
}
