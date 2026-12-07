using Worklane.Domain.Enums;

namespace Worklane.Application.Common.Authorization.AuthorizationInfo
{
    public sealed record ProjectMembershipInfo(ProjectRole? Role, bool IsTeamOwner, Guid TeamId);
}
