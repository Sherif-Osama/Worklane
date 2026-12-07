using Worklane.Domain.Entities;

namespace Worklane.Domain.Common.Events.Projects
{
    public record ProjectMemberAddedDomainEvent(ProjectMember member) : IDomainEvent;
}