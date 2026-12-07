using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Projects;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnProjectOwnershipTransferredHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<ProjectOwnershipTransferredDomainEvent>>
    {
        public Task Handle(DomainEventNotification<ProjectOwnershipTransferredDomainEvent> notification,
            CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var metadata = JsonSerializer.Serialize(new
            {
                previousOwnerUserId = domainEvent.PreviousOwnerUserId,
                newOwnerUserId = domainEvent.NewOwnerUserId
            });

            return activityLogWriter.WriteProjectActivityAsync(domainEvent.ProjectId, domainEvent.ActorUserId,
                ActivityTypes.ProjectOwnershipTransferred, EntityType.Project, domainEvent.ProjectId.ToString(), metadata,
                cancellationToken);
        }
    }
}
