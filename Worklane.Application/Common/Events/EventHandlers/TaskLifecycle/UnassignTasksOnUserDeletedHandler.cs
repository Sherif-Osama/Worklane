using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.TaskLifecycle
{
    public sealed class UnassignTasksOnUserDeletedHandler(ITaskRepository taskRepository)
        : INotificationHandler<DomainEventNotification<UserDeletedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserDeletedDomainEvent> notification, CancellationToken cancellationToken)
            => taskRepository.UnassignActiveTasksAsync(notification.DomainEvent.UserId, cancellationToken);
    }
}