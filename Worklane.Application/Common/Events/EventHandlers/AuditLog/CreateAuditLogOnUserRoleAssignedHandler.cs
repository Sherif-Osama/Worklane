using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.AuditLog;
using Worklane.Application.Common.AuditLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.AuditLog
{
    public sealed class CreateAuditLogOnUserRoleAssignedHandler(IAuditLogWriter auditLogWriter) : INotificationHandler<DomainEventNotification<UserRoleAssignedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserRoleAssignedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var details = JsonSerializer.Serialize(new
            {
                roleId = domainEvent.RoleId
            });

            return auditLogWriter.WriteAsync(AuditLogActions.UserRoleAssigned, EntityType.User,
                domainEvent.UserId.ToString(), details, cancellationToken);
        }
    }
}