using MediatR;
using Worklane.Application.Abstractions.AuditLog;
using Worklane.Application.Common.AuditLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.AuditLog
{

    public sealed class CreateAuditLogOnUserDeactivatedHandler(IAuditLogWriter auditLogWriter)
        : INotificationHandler<DomainEventNotification<UserDeactivatedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserDeactivatedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            return auditLogWriter.WriteAsync(AuditLogActions.UserDeactivated, EntityType.User, domainEvent.UserId.ToString(),
                null, cancellationToken);
        }
    }
}