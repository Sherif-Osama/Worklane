using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.TaskLifecycle
{
    public sealed class UnassignTasksOnUserDeactivatedHandler(ITaskRepository taskRepository)
        : INotificationHandler<DomainEventNotification<UserDeactivatedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserDeactivatedDomainEvent> notification, CancellationToken cancellationToken)
            => taskRepository.UnassignActiveTasksAsync(notification.DomainEvent.UserId, cancellationToken);
    }
}