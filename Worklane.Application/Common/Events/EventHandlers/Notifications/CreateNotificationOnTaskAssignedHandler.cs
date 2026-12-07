using MediatR;
using Worklane.Application.Abstractions.Notifications;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Tasks;
using Worklane.Domain.Enums;
namespace Worklane.Application.Common.Events.EventHandlers.Notifications
{
    public sealed class CreateNotificationOnTaskAssignedHandler(INotificationWriter notificationWriter)
        : INotificationHandler<DomainEventNotification<TaskAssignedDomainEvent>>
    {
        public async Task Handle(DomainEventNotification<TaskAssignedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            if (domainEvent.ActorUserId == domainEvent.AssignedUserId)
                return;

            await notificationWriter.CreateIfEnabledAsync(domainEvent.AssignedUserId, NotificationType.TaskAssigned,
                "Task Assigned", "You have been assigned to a task.",
                EntityType.Task, domainEvent.Task.Id.ToString(), cancellationToken);
        }
    }
}