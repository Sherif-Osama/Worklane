using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Common.Events.Projects;

namespace Worklane.Application.Common.Events.EventHandlers.TaskLifecycle
{
    public sealed class UnassignTasksOnProjectMemberRemovedHandler(ITaskRepository taskRepository)
        : INotificationHandler<DomainEventNotification<ProjectMemberRemovedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<ProjectMemberRemovedDomainEvent> notification, CancellationToken cancellationToken)
        {
            return taskRepository.UnassignActiveTasksByProjectAsync(notification.DomainEvent.ProjectId,
                notification.DomainEvent.RemovedUserId, cancellationToken);
        }
    }
}
