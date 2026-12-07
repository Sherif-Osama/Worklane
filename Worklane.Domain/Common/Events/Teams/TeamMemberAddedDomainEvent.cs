using Worklane.Domain.Entities;

namespace Worklane.Domain.Common.Events.Teams
{
    public record TeamMemberAddedDomainEvent(TeamMember Member) : IDomainEvent;
}
