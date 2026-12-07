using Worklane.Domain.Enums;

namespace Worklane.Domain.Common.Events.Projects
{
    public sealed record ProjectMemberRoleChangedDomainEvent(Guid ProjectId, long MemberId, Guid MemberUserId, Guid ActorUserId,
        ProjectRole OldRole, ProjectRole NewRole) : IDomainEvent;
}