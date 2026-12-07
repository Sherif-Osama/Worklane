using Worklane.Domain.Entities;

namespace Worklane.Domain.Common.Events.Tasks
{
    public sealed record TaskAssignedDomainEvent(TaskItem Task, Guid? PreviousAssigneeUserId, Guid AssignedUserId, Guid ActorUserId) : IDomainEvent;
}