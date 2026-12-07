using MediatR;
using Worklane.Application.Abstractions.AuditLog;
using Worklane.Application.Common.AuditLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.AuditLog
{
    public sealed class CreateAuditLogOnUserDeletedHandler(IAuditLogWriter auditLogWriter)
        : INotificationHandler<DomainEventNotification<UserDeletedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserDeletedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            return auditLogWriter.WriteAsync(AuditLogActions.UserDeleted, EntityType.User, domainEvent.UserId.ToString(),
                null, cancellationToken);
        }
    }
}