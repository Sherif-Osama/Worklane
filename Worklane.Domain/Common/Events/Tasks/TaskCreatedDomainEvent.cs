using Worklane.Domain.Entities;

namespace Worklane.Domain.Common.Events.Tasks
{
    public sealed record TaskCreatedDomainEvent(TaskItem Task) : IDomainEvent;
}