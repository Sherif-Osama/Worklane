namespace Worklane.Domain.Common.Events.Teams
{
    public record TeamDeletedDomainEvent(Guid teamId) : IDomainEvent;
}