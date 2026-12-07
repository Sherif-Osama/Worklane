using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.AuditLog;
using Worklane.Application.Common.AuditLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.AuditLog
{
    public sealed class CreateAuditLogOnUserRoleRevokedHandler(IAuditLogWriter auditLogWriter) : INotificationHandler<DomainEventNotification<UserRoleRevokedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserRoleRevokedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var details = JsonSerializer.Serialize(new
            {
                roleId = domainEvent.RoleId
            });

            return auditLogWriter.WriteAsync(AuditLogActions.UserRoleRevoked, EntityType.User, domainEvent.UserId.ToString(),
                details, cancellationToken);
        }
    }
}