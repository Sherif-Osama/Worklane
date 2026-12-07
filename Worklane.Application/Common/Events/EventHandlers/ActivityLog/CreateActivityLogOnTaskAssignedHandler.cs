using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Tasks;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnTaskAssignedHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<TaskAssignedDomainEvent>>
    {
        public async Task Handle(DomainEventNotification<TaskAssignedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;
            var task = domainEvent.Task;

            var metadata = JsonSerializer.Serialize(new
            {
                previousAssigneeUserId = domainEvent.PreviousAssigneeUserId,
                assignedUserId = domainEvent.AssignedUserId
            });

            await activityLogWriter.WriteProjectActivityAsync(task.ProjectId, domainEvent.ActorUserId, ActivityTypes.TaskAssigned,
                EntityType.Task, task.Id.ToString(), metadata, cancellationToken);
        }
    }
}