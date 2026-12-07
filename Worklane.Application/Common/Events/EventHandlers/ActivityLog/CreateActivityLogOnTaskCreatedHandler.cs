using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Tasks;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnTaskCreatedHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<TaskCreatedDomainEvent>>
    {
        public async Task Handle(DomainEventNotification<TaskCreatedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var task = notification.DomainEvent.Task;

            var metadata = JsonSerializer.Serialize(new
            {
                taskTitle = task.Title
            });

            await activityLogWriter.WriteProjectActivityAsync(task.ProjectId, task.CreatedBy, ActivityTypes.TaskCreated,
                EntityType.Task, task.Id.ToString(), metadata, cancellationToken);
        }
    }
}