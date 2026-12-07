namespace Worklane.Domain.Common.Events.Tasks
{
    public sealed record TaskChecklistChangedDomainEvent(long TaskId) : IDomainEvent;
}