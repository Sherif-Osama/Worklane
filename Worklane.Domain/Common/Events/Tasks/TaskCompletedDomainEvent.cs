using Worklane.Domain.Entities;
using Worklane.Domain.Enums;

namespace Worklane.Domain.Common.Events.Tasks
{
    public sealed record TaskStatusChangedDomainEvent(TaskItem Task, TaskItemStatus FromStatus, TaskItemStatus ToStatus, Guid ActorUserId) : IDomainEvent;
}